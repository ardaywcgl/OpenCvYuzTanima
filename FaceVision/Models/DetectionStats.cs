namespace FaceVision.Models;

/// <summary>
/// Canlı analiz ve performans istatistikleri.
/// </summary>
public class DetectionStats
{
    public double Fps { get; set; }
    public int DetectedFacesCount { get; set; }
    public int DetectedEyesCount { get; set; }
    public double ProcessingTimeMs { get; set; }
    public int FrameWidth { get; set; }
    public int FrameHeight { get; set; }
}
