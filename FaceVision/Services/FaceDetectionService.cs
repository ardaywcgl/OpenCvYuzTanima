using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using FaceVision.Models;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace FaceVision.Services;

/// <summary>
/// Bilgisayar görüsü (Haar Cascades, filtreler ve çizim) işlemlerini yöneten servis.
/// </summary>
public class FaceDetectionService : IFaceDetectionService
{
    private CascadeClassifier? _faceClassifier;
    private CascadeClassifier? _eyeClassifier;

    private readonly Stopwatch _stopwatch = new();
    private DateTime _lastFpsCalcTime = DateTime.UtcNow;
    private int _frameCount = 0;
    private double _currentFps = 0.0;
    private bool _disposed;

    public bool IsFaceModelLoaded => _faceClassifier != null && !_faceClassifier.Empty();
    public bool IsEyeModelLoaded => _eyeClassifier != null && !_eyeClassifier.Empty();

    public bool InitializeModels(string? customCascadeDir = null)
    {
        string baseDir = customCascadeDir ?? AppDomain.CurrentDomain.BaseDirectory;

        // Olası dizinleri tara
        string[] searchPaths = new[]
        {
            Path.Combine(baseDir, "Cascades"),
            baseDir,
            Path.Combine(baseDir, "..", "..", "..", "Cascades"),
            Path.Combine(Directory.GetCurrentDirectory(), "Cascades")
        };

        string? faceXml = FindFile(searchPaths, "haarcascade_frontalface_default.xml");
        string? eyeXml = FindFile(searchPaths, "haarcascade_eye.xml");

        if (faceXml != null && File.Exists(faceXml))
        {
            _faceClassifier?.Dispose();
            _faceClassifier = new CascadeClassifier(faceXml);
        }

        if (eyeXml != null && File.Exists(eyeXml))
        {
            _eyeClassifier?.Dispose();
            _eyeClassifier = new CascadeClassifier(eyeXml);
        }

        return IsFaceModelLoaded;
    }

    private static string? FindFile(string[] paths, string filename)
    {
        foreach (var p in paths)
        {
            string full = Path.GetFullPath(Path.Combine(p, filename));
            if (File.Exists(full))
                return full;
        }
        return null;
    }

    public (Bitmap ProcessedBitmap, DetectionStats Stats) ProcessFrame(Mat rawFrame, DetectionSettings settings)
    {
        _stopwatch.Restart();

        int faceCount = 0;
        int eyeCount = 0;

        // İşlenecek ve çizilecek kopya mat
        using var workingFrame = rawFrame.Clone();

        // Filtre modunu uygula
        using var filteredFrame = ApplyFilter(workingFrame, settings.FilterMode);

        // Algılama için Gri Ton matı hazırla
        using var grayFrame = new Mat();
        if (filteredFrame.Channels() == 1)
        {
            filteredFrame.CopyTo(grayFrame);
        }
        else
        {
            Cv2.CvtColor(filteredFrame, grayFrame, ColorConversionCodes.BGR2GRAY);
        }
        Cv2.EqualizeHist(grayFrame, grayFrame);

        // Yüz Tespiti
        Rect[] detectedFaces = Array.Empty<Rect>();
        if (settings.EnableFaceDetection && IsFaceModelLoaded)
        {
            detectedFaces = _faceClassifier!.DetectMultiScale(
                image: grayFrame,
                scaleFactor: Math.Max(1.05, settings.ScaleFactor),
                minNeighbors: Math.Max(1, settings.MinNeighbors),
                flags: HaarDetectionTypes.ScaleImage,
                minSize: settings.MinFaceSize
            );

            faceCount = detectedFaces.Length;

            for (int i = 0; i < detectedFaces.Length; i++)
            {
                var face = detectedFaces[i];
                DrawStyledBoundingBox(workingFrame, face, settings.FaceBoxColor, settings.BoxThickness);

                if (settings.ShowLabels)
                {
                    string label = $"Yuz #{i + 1}";
                    DrawLabel(workingFrame, face, label, settings.FaceBoxColor);
                }

                // Göz Tespiti (Yüz içinde ROI odaklı arama)
                if (settings.EnableEyeDetection && IsEyeModelLoaded)
                {
                    using var faceRoiGray = new Mat(grayFrame, face);
                    var eyes = _eyeClassifier!.DetectMultiScale(
                        image: faceRoiGray,
                        scaleFactor: 1.15,
                        minNeighbors: 5,
                        flags: HaarDetectionTypes.ScaleImage,
                        minSize: settings.MinEyeSize
                    );

                    eyeCount += eyes.Length;

                    foreach (var eye in eyes)
                    {
                        var eyeGlobalRect = new Rect(face.X + eye.X, face.Y + eye.Y, eye.Width, eye.Height);
                        Cv2.Rectangle(workingFrame, eyeGlobalRect, settings.EyeBoxColor, Math.Max(1, settings.BoxThickness - 1));
                    }
                }
            }
        }
        else if (settings.EnableEyeDetection && IsEyeModelLoaded)
        {
            // Yüz tespiti kapalı ancak göz tespiti açıksa tüm ekranda ara
            var eyes = _eyeClassifier!.DetectMultiScale(
                image: grayFrame,
                scaleFactor: 1.15,
                minNeighbors: 5,
                flags: HaarDetectionTypes.ScaleImage,
                minSize: settings.MinEyeSize
            );

            eyeCount = eyes.Length;
            foreach (var eye in eyes)
            {
                Cv2.Rectangle(workingFrame, eye, settings.EyeBoxColor, settings.BoxThickness);
            }
        }

        _stopwatch.Stop();
        double elapsedMs = _stopwatch.Elapsed.TotalMilliseconds;

        // FPS Hesaplama
        _frameCount++;
        var now = DateTime.UtcNow;
        var diff = (now - _lastFpsCalcTime).TotalSeconds;
        if (diff >= 0.5)
        {
            _currentFps = _frameCount / diff;
            _frameCount = 0;
            _lastFpsCalcTime = now;
        }

        var stats = new DetectionStats
        {
            Fps = Math.Round(_currentFps, 1),
            DetectedFacesCount = faceCount,
            DetectedEyesCount = eyeCount,
            ProcessingTimeMs = Math.Round(elapsedMs, 1),
            FrameWidth = rawFrame.Width,
            FrameHeight = rawFrame.Height
        };

        // UI için Bitmap oluşturma
        Bitmap bitmap = BitmapConverter.ToBitmap(workingFrame);
        return (bitmap, stats);
    }

    private static Mat ApplyFilter(Mat src, ImageFilterMode mode)
    {
        var dst = new Mat();
        switch (mode)
        {
            case ImageFilterMode.Grayscale:
                Cv2.CvtColor(src, dst, ColorConversionCodes.BGR2GRAY);
                Cv2.CvtColor(dst, dst, ColorConversionCodes.GRAY2BGR);
                break;

            case ImageFilterMode.CannyEdge:
                using (var gray = new Mat())
                {
                    Cv2.CvtColor(src, gray, ColorConversionCodes.BGR2GRAY);
                    Cv2.Canny(gray, dst, 50, 150);
                    Cv2.CvtColor(dst, dst, ColorConversionCodes.GRAY2BGR);
                }
                break;

            case ImageFilterMode.GaussianBlur:
                Cv2.GaussianBlur(src, dst, new OpenCvSharp.Size(15, 15), 0);
                break;

            case ImageFilterMode.Sepia:
                using (var kernel = new Mat(3, 3, MatType.CV_32F, new float[]
                {
                    0.272f, 0.534f, 0.131f,
                    0.349f, 0.686f, 0.168f,
                    0.393f, 0.769f, 0.189f
                }))
                {
                    Cv2.Transform(src, dst, kernel);
                }
                break;

            case ImageFilterMode.Normal:
            default:
                src.CopyTo(dst);
                break;
        }
        return dst;
    }

    private static void DrawStyledBoundingBox(Mat img, Rect rect, Scalar color, int thickness)
    {
        // Ana dikdörtgen
        Cv2.Rectangle(img, rect, color, thickness);

        // Köşeleri vurgula (Modern HUD efekti)
        int cornerLen = Math.Min(rect.Width, rect.Height) / 5;
        int cornerThick = thickness + 2;

        // Sol-Üst
        Cv2.Line(img, new OpenCvSharp.Point(rect.X, rect.Y), new OpenCvSharp.Point(rect.X + cornerLen, rect.Y), color, cornerThick);
        Cv2.Line(img, new OpenCvSharp.Point(rect.X, rect.Y), new OpenCvSharp.Point(rect.X, rect.Y + cornerLen), color, cornerThick);

        // Sağ-Üst
        Cv2.Line(img, new OpenCvSharp.Point(rect.Right, rect.Y), new OpenCvSharp.Point(rect.Right - cornerLen, rect.Y), color, cornerThick);
        Cv2.Line(img, new OpenCvSharp.Point(rect.Right, rect.Y), new OpenCvSharp.Point(rect.Right, rect.Y + cornerLen), color, cornerThick);

        // Sol-Alt
        Cv2.Line(img, new OpenCvSharp.Point(rect.X, rect.Bottom), new OpenCvSharp.Point(rect.X + cornerLen, rect.Bottom), color, cornerThick);
        Cv2.Line(img, new OpenCvSharp.Point(rect.X, rect.Bottom), new OpenCvSharp.Point(rect.X, rect.Bottom - cornerLen), color, cornerThick);

        // Sağ-Alt
        Cv2.Line(img, new OpenCvSharp.Point(rect.Right, rect.Bottom), new OpenCvSharp.Point(rect.Right - cornerLen, rect.Bottom), color, cornerThick);
        Cv2.Line(img, new OpenCvSharp.Point(rect.Right, rect.Bottom), new OpenCvSharp.Point(rect.Right, rect.Bottom - cornerLen), color, cornerThick);
    }

    private static void DrawLabel(Mat img, Rect rect, string text, Scalar color)
    {
        var font = HersheyFonts.HersheySimplex;
        double fontScale = 0.55;
        int baseline = 0;
        var textSize = Cv2.GetTextSize(text, font, fontScale, 1, out baseline);

        var bgRect = new Rect(rect.X, Math.Max(0, rect.Y - textSize.Height - 8), textSize.Width + 10, textSize.Height + 6);
        Cv2.Rectangle(img, bgRect, Scalar.FromRgb(20, 24, 30), -1);
        Cv2.Rectangle(img, bgRect, color, 1);

        Cv2.PutText(img, text, new OpenCvSharp.Point(bgRect.X + 5, bgRect.Y + textSize.Height + 1), font, fontScale, Scalar.White, 1, LineTypes.AntiAlias);
    }

    public string? SaveSnapshot(Bitmap bitmap, string? targetDirectory = null)
    {
        try
        {
            string dir = targetDirectory ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Snapshots");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            string filename = $"FaceVision_Snapshot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            string fullPath = Path.Combine(dir, filename);
            bitmap.Save(fullPath, System.Drawing.Imaging.ImageFormat.Png);
            return fullPath;
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _faceClassifier?.Dispose();
        _eyeClassifier?.Dispose();
        GC.SuppressFinalize(this);
    }
}
