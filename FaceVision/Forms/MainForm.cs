using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FaceVision.Models;
using FaceVision.Services;
using OpenCvSharp;

namespace FaceVision.Forms;

public partial class MainForm : Form
{
    private readonly ICameraService _cameraService;
    private readonly IFaceDetectionService _detectionService;
    private readonly DetectionSettings _settings;
    private Bitmap? _lastFrameBitmap;
    private readonly object _renderLock = new();

    public MainForm()
    {
        InitializeComponent();

        _cameraService = new CameraService();
        _detectionService = new FaceDetectionService();
        _settings = new DetectionSettings();

        SetupUIEvents();
    }

    private void SetupUIEvents()
    {
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        btnStart.Click += BtnStart_Click;
        btnStop.Click += BtnStop_Click;
        btnSnapshot.Click += BtnSnapshot_Click;
        btnOpenFolder.Click += BtnOpenFolder_Click;

        chkFaceDetection.CheckedChanged += (s, e) => _settings.EnableFaceDetection = chkFaceDetection.Checked;
        chkEyeDetection.CheckedChanged += (s, e) => _settings.EnableEyeDetection = chkEyeDetection.Checked;
        chkShowLabels.CheckedChanged += (s, e) => _settings.ShowLabels = chkShowLabels.Checked;

        numMinNeighbors.ValueChanged += (s, e) => _settings.MinNeighbors = (int)numMinNeighbors.Value;

        cmbFilter.SelectedIndexChanged += CmbFilter_SelectedIndexChanged;
        cmbBoxColor.SelectedIndexChanged += CmbBoxColor_SelectedIndexChanged;

        _cameraService.FrameCaptured += CameraService_FrameCaptured;
        _cameraService.ErrorOccurred += CameraService_ErrorOccurred;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        // Varsayılan seçimler
        cmbFilter.SelectedIndex = 0;
        cmbBoxColor.SelectedIndex = 0;

        // Modelleri yükle
        bool loaded = _detectionService.InitializeModels();
        if (!loaded)
        {
            lblStatus.Text = "Uyarı: Haar Cascade yüz modeli bulunamadı! Cascades/ klasörünü kontrol edin.";
            lblStatus.ForeColor = Color.OrangeRed;
        }
        else
        {
            lblStatus.Text = "Sistem hazır. Modeller başarıyla yüklendi.";
        }
    }

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        btnStart.Enabled = false;
        lblStatus.Text = "Kamera başlatılıyor...";

        bool started = _cameraService.Start(0);
        if (started)
        {
            btnStop.Enabled = true;
            btnSnapshot.Enabled = true;
            lblResolutionVal.Text = $"{_cameraService.FrameWidth} x {_cameraService.FrameHeight}";
            lblStatus.Text = "Kamera aktif ve analiz yapılıyor.";
            lblStatus.ForeColor = Color.FromArgb(0, 220, 130);
        }
        else
        {
            btnStart.Enabled = true;
        }
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        _cameraService.Stop();
        btnStart.Enabled = true;
        btnStop.Enabled = false;
        btnSnapshot.Enabled = false;

        lblStatus.Text = "Kamera durduruldu.";
        lblStatus.ForeColor = Color.FromArgb(148, 163, 184);

        lblFpsVal.Text = "0.0 FPS";
        lblFacesCountVal.Text = "0 Yüz";
        lblEyesCountVal.Text = "0 Göz";
        lblLatencyVal.Text = "0.0 ms";
    }

    private void BtnSnapshot_Click(object? sender, EventArgs e)
    {
        lock (_renderLock)
        {
            if (_lastFrameBitmap != null)
            {
                using var copyBitmap = new Bitmap(_lastFrameBitmap);
                string? savedPath = _detectionService.SaveSnapshot(copyBitmap);

                if (!string.IsNullOrEmpty(savedPath))
                {
                    lblStatus.Text = $"Snapshot başarıyla kaydedildi: {Path.GetFileName(savedPath)}";
                    lblStatus.ForeColor = Color.FromArgb(56, 189, 248);
                }
                else
                {
                    lblStatus.Text = "Snapshot kaydedilemedi!";
                    lblStatus.ForeColor = Color.OrangeRed;
                }
            }
        }
    }

    private void BtnOpenFolder_Click(object? sender, EventArgs e)
    {
        string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Snapshots");
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = dir,
                UseShellExecute = true,
                Verb = "open"
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Klasör açılamadı: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CameraService_FrameCaptured(object? sender, Mat rawFrame)
    {
        using (rawFrame)
        {
            if (IsDisposed || !IsHandleCreated)
                return;

            var (processedBitmap, stats) = _detectionService.ProcessFrame(rawFrame, _settings);

            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed)
                    {
                        processedBitmap.Dispose();
                        return;
                    }

                    lock (_renderLock)
                    {
                        var old = pictureBoxCamera.Image;
                        pictureBoxCamera.Image = processedBitmap;
                        _lastFrameBitmap = processedBitmap;
                        old?.Dispose();
                    }

                    // İstatistikleri güncelle
                    lblFpsVal.Text = $"{stats.Fps:F1} FPS";
                    lblFacesCountVal.Text = $"{stats.DetectedFacesCount} Yüz";
                    lblEyesCountVal.Text = $"{stats.DetectedEyesCount} Göz";
                    lblLatencyVal.Text = $"{stats.ProcessingTimeMs:F1} ms";
                }));
            }
            catch (ObjectDisposedException)
            {
                processedBitmap.Dispose();
            }
        }
    }

    private void CameraService_ErrorOccurred(object? sender, string errorMessage)
    {
        if (IsDisposed || !IsHandleCreated)
            return;

        BeginInvoke(new Action(() =>
        {
            lblStatus.Text = $"Hata: {errorMessage}";
            lblStatus.ForeColor = Color.OrangeRed;
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            btnSnapshot.Enabled = false;
        }));
    }

    private void CmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _settings.FilterMode = cmbFilter.SelectedIndex switch
        {
            1 => ImageFilterMode.Grayscale,
            2 => ImageFilterMode.CannyEdge,
            3 => ImageFilterMode.GaussianBlur,
            4 => ImageFilterMode.Sepia,
            _ => ImageFilterMode.Normal
        };
    }

    private void CmbBoxColor_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _settings.FaceBoxColor = cmbBoxColor.SelectedIndex switch
        {
            1 => Scalar.FromRgb(0, 180, 255), // Neon Mavi
            2 => Scalar.FromRgb(255, 60, 60),  // Parlak Kırmızı
            3 => Scalar.FromRgb(255, 220, 0),  // Sarı
            4 => Scalar.FromRgb(255, 255, 255),// Beyaz
            _ => Scalar.FromRgb(0, 220, 130)  // Neon Yeşil
        };
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _cameraService.Stop();
        _cameraService.Dispose();
        _detectionService.Dispose();

        lock (_renderLock)
        {
            pictureBoxCamera.Image?.Dispose();
            pictureBoxCamera.Image = null;
        }
    }
}
