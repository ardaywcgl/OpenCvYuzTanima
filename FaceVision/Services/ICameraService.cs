using System;
using OpenCvSharp;

namespace FaceVision.Services;

public interface ICameraService : IDisposable
{
    bool IsRunning { get; }
    int FrameWidth { get; }
    int FrameHeight { get; }

    event EventHandler<Mat>? FrameCaptured;
    event EventHandler<string>? ErrorOccurred;

    bool Start(int cameraIndex = 0);
    void Stop();
}
