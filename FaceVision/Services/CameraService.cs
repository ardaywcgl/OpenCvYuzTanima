using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;

namespace FaceVision.Services;

/// <summary>
/// Kamera aygıtını yöneten, arka plan iş parçacığında kare yakalayan servis.
/// </summary>
public class CameraService : ICameraService
{
    private VideoCapture? _capture;
    private CancellationTokenSource? _cts;
    private Task? _captureTask;
    private readonly object _lockObject = new();
    private bool _disposed;

    public bool IsRunning => _capture != null && _capture.IsOpened() && _cts != null && !_cts.IsCancellationRequested;
    public int FrameWidth { get; private set; }
    public int FrameHeight { get; private set; }

    public event EventHandler<Mat>? FrameCaptured;
    public event EventHandler<string>? ErrorOccurred;

    public bool Start(int cameraIndex = 0)
    {
        lock (_lockObject)
        {
            if (IsRunning)
                return true;

            try
            {
                _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.ANY);

                if (!_capture.IsOpened())
                {
                    ErrorOccurred?.Invoke(this, "Kamera aygıtı açılamadı. Lütfen kameranın başka bir uygulama tarafından kullanılmadığından emin olun.");
                    _capture.Dispose();
                    _capture = null;
                    return false;
                }

                FrameWidth = (int)_capture.Get(VideoCaptureProperties.FrameWidth);
                FrameHeight = (int)_capture.Get(VideoCaptureProperties.FrameHeight);

                _cts = new CancellationTokenSource();
                var token = _cts.Token;

                _captureTask = Task.Run(() => CaptureLoop(token), token);
                return true;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Kamera başlatılırken hata oluştu: {ex.Message}");
                Stop();
                return false;
            }
        }
    }

    public void Stop()
    {
        lock (_lockObject)
        {
            try
            {
                if (_cts != null)
                {
                    _cts.Cancel();
                    try
                    {
                        _captureTask?.Wait(500);
                    }
                    catch { /* Bekleme iptali tolere edilir */ }
                    _cts.Dispose();
                    _cts = null;
                }

                if (_capture != null)
                {
                    if (_capture.IsOpened())
                        _capture.Release();
                    _capture.Dispose();
                    _capture = null;
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"Kamera durdurulurken hata: {ex.Message}");
            }
        }
    }

    private void CaptureLoop(CancellationToken token)
    {
        using var frame = new Mat();

        while (!token.IsCancellationRequested)
        {
            try
            {
                if (_capture == null || !_capture.IsOpened())
                    break;

                if (_capture.Read(frame) && !frame.Empty())
                {
                    // UI veya işleme katmanına karenin kopyasını güvenle iletiyoruz
                    var cloned = frame.Clone();
                    FrameCaptured?.Invoke(this, cloned);
                }
                else
                {
                    // Kısa bir bekleme
                    Thread.Sleep(10);
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    ErrorOccurred?.Invoke(this, $"Kare yakalama hatası: {ex.Message}");
                }
                break;
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
        GC.SuppressFinalize(this);
    }
}
