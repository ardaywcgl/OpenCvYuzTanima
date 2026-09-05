using OpenCvSharp;

namespace FaceVision.Models;

/// <summary>
/// Yüz ve göz tespiti için canlı yapılandırma ayarları.
/// </summary>
public class DetectionSettings
{
    public bool EnableFaceDetection { get; set; } = true;
    public bool EnableEyeDetection { get; set; } = false;
    public double ScaleFactor { get; set; } = 1.15;
    public int MinNeighbors { get; set; } = 4;
    public Size MinFaceSize { get; set; } = new Size(30, 30);
    public Size MinEyeSize { get; set; } = new Size(15, 15);
    public Scalar FaceBoxColor { get; set; } = Scalar.FromRgb(0, 220, 130); // Parlak Modern Yeşil
    public Scalar EyeBoxColor { get; set; } = Scalar.FromRgb(0, 180, 255); // Parlak Modern Mavi
    public int BoxThickness { get; set; } = 2;
    public bool ShowLabels { get; set; } = true;
    public ImageFilterMode FilterMode { get; set; } = ImageFilterMode.Normal;
}
