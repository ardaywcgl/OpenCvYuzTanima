namespace FaceVision.Models;

/// <summary>
/// Kamera akışına uygulanabilecek görüntü işleme ve filtre modları.
/// </summary>
public enum ImageFilterMode
{
    Normal = 0,
    Grayscale = 1,
    CannyEdge = 2,
    GaussianBlur = 3,
    Sepia = 4
}
