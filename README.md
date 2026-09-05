<div align="center">

# ⚡ FaceVision Studio Pro
### Real-Time Face & Eye Detection Engine with Computer Vision

[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![OpenCvSharp4](https://img.shields.io/badge/OpenCvSharp-4.11-5C3EE8?style=for-the-badge&logo=opencv&logoColor=white)](https://github.com/shimat/opencvsharp)
[![C# 13](https://img.shields.io/badge/C%23-13.0-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D4?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)

<p align="center">
  <b>FaceVision Studio</b> is a modern, high-performance desktop application built with <b>.NET 9</b> and <b>OpenCvSharp4</b>. It provides real-time facial feature extraction, eye tracking, dynamic image filtering, live performance telemetry (FPS / latency), and snapshot archiving through an asynchronous, memory-leak-free architecture.
</p>

[English](#-key-features) • [Türkçe Dokümantasyon](#-türkçe-özet) • [Architecture](#-system-architecture) • [Getting Started](#-getting-started)

</div>

---

## 🌟 Key Features

- **⚡ Real-Time Face Detection**: Utilizes optimized Haar Feature-based Cascade Classifiers (`haarcascade_frontalface_default.xml`) for ultra-low latency detection.
- **👁️ Eye Tracking & ROI Analysis**: Nested detection algorithms to detect and track eyes within detected facial regions.
- **🎨 Modern Dark Dashboard UI**: High-contrast, ergonomic dark theme with HUD-style corner bounding boxes and live object labels.
- **🧪 Dynamic Image Processing Filters**:
  - `Normal (RGB)`
  - `Grayscale`
  - `Canny Edge Detection`
  - `Gaussian Blur`
  - `Sepia Tone`
- **📊 Real-Time Telemetry & HUD**: Live monitoring of **FPS**, **Face Count**, **Eye Count**, **Processing Latency (ms)**, and **Input Resolution**.
- **📸 Instant Snapshot Archiving**: Captures and saves annotated video frames to a structured `Snapshots/` folder with precise millisecond timestamps.
- **🛡️ Clean Architecture & Zero Memory Leaks**: Event-driven background worker threads and deterministic OpenCV `Mat` lifecycle management with `IDisposable`.

---

## 🏗️ System Architecture

FaceVision is built with clean separation of concerns, ensuring maximum maintainability and testability:

```
FaceVision.sln
│
├── FaceVision/
│   ├── Cascades/                     # Haar Cascade trained XML models
│   │   ├── haarcascade_frontalface_default.xml
│   │   └── haarcascade_eye.xml
│   │
│   ├── Models/                       # Domain data transfer & configuration objects
│   │   ├── DetectionSettings.cs      # Live runtime parameters
│   │   ├── DetectionStats.cs         # Telemetry metrics (FPS, Latency, Count)
│   │   └── ImageFilterMode.cs        # Computer vision filter modes
│   │
│   ├── Services/                     # Business logic & Computer Vision pipeline
│   │   ├── ICameraService.cs         # Camera capture abstraction
│   │   ├── CameraService.cs          # Thread-safe background frame grabber
│   │   ├── IFaceDetectionService.cs  # CV processing interface
│   │   └── FaceDetectionService.cs   # Cascade evaluation, filtering & drawing
│   │
│   ├── Forms/                        # Presentation layer
│   │   ├── MainForm.cs               # UI interaction & event listeners
│   │   └── MainForm.Designer.cs      # Modern layout & controls
│   │
│   ├── Program.cs                    # Application entry point
│   └── FaceVision.csproj             # SDK configuration & dependencies
```

---

## 🛠️ Tech Stack & Dependencies

| Technology | Purpose |
|---|---|
| **C# 13 / .NET 9.0** | Core runtime, modern language features & high-performance asynchronous tasks |
| **OpenCvSharp4 (v4.11)** | Native OpenCV wrapper for image processing & Haar Cascades |
| **Windows Forms** | Desktop user interface and hardware-accelerated rendering |
| **Haar Cascade Classifiers** | Machine learning object detection algorithms |

---

## 🚀 Getting Started

### Prerequisites
- Windows 10 or Windows 11
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- Integrated or USB Webcam

### 1. Clone the Repository
```bash
git clone https://github.com/ardaywcgl/OpenCvYuzTanima.git
cd OpenCvYuzTanima
```

### 2. Restore Dependencies & Build
```bash
dotnet restore FaceVision.sln
dotnet build FaceVision.sln -c Release
```

### 3. Run the Application
```bash
dotnet run --project FaceVision/FaceVision.csproj
```

---

## 🎮 How to Use

1. **Start Camera**: Click `▶ Başlat` to initialize video capture stream.
2. **Configure Detection**:
   - Toggle **Yüz Tespiti (Frontal Face)** or **Göz Tespiti (Eye Tracking)**.
   - Adjust **Hassasiyet (Neighbors)** slider to tune algorithm strictness.
   - Choose your preferred **Kutu Rengi** (Neon Green, Neon Blue, Red, Yellow, White).
3. **Apply Filters**: Switch between Normal, Grayscale, Canny Edge, Gaussian Blur, or Sepia in real-time.
4. **Take Snapshots**: Click `📸 Fotoğraf Çek` to save the analyzed frame to disk.
5. **Open Storage**: Click `📁 Klasörü Aç` to instantly inspect saved snapshots.

---

## 🇹🇷 Türkçe Özet

**FaceVision Studio**, modern C# (.NET 9) ve OpenCvSharp4 kütüphanesi kullanılarak geliştirilmiş, gerçek zamanlı yüz ve göz tespiti yapan gelişmiş bir bilgisayar görüsü masaüstü uygulamasıdır.

### 📌 Öne Çıkan Nitelikler
- **Gerçek Zamanlı Yüz ve Göz Algılama**: Haar Cascade sınıflandırıcıları ile yüksek doğruluk ve düşük gecikme süresi.
- **Modern Koyu Dashboard Arayüzü**: HUD tarzı köşe işaretlemeleri, etiketler ve canlı telemetri (FPS, yüz/göz sayısı, ms gecikme, çözünürlük).
- **Görüntü İşleme Filtreleri**: Gri tonlama, Canny kenar tespiti, Gaussian bulanıklaştırma ve sepia efektleri.
- **Anlık Fotoğraf Kaydı (Snapshot)**: İşlenmiş kareyi tek tıkla `Snapshots/` dizinine zaman damgasıyla kaydetme.
- **Temiz Mimari**: Spagetti kod içermeyen, `CameraService` ve `FaceDetectionService` katmanlarına ayrılmış, bellek sızıntısı yapmayan sağlam OOP mimarisi.

---

## 👨‍💻 Author & Maintainer

**Yasir Arda Ayvacıoğlu**  
- GitHub: [@ardaywcgl](https://github.com/ardaywcgl)  
- Email: [yasirardaayvacioglu@gmail.com](mailto:yasirardaayvacioglu@gmail.com)

---

## 📝 License

Distributed under the **MIT License**. See [`LICENSE`](LICENSE) for more information.
