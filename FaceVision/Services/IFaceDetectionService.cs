using System;
using System.Drawing;
using FaceVision.Models;
using OpenCvSharp;

namespace FaceVision.Services;

public interface IFaceDetectionService : IDisposable
{
    bool IsFaceModelLoaded { get; }
    bool IsEyeModelLoaded { get; }

    bool InitializeModels(string? customCascadeDir = null);
    (Bitmap ProcessedBitmap, DetectionStats Stats) ProcessFrame(Mat rawFrame, DetectionSettings settings);
    string? SaveSnapshot(Bitmap bitmap, string? targetDirectory = null);
}
