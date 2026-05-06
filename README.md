# DIP - Digital Image Processing Application 🖼️

A professional Windows Forms application developed in C# for performing advanced digital image processing (DIP) operations. This project leverages the power of the **OpenCV** library to provide high-performance image manipulation and analysis tools.

## 🛠 Tech Stack
* **Language:** C#
* **Framework:** .NET Framework 4.7.2
* **Library:** OpenCV (via Emgu CV or DLL references)
* **UI:** Windows Forms (WinForms)

## 🌟 Key Features
* **Image Loading & Handling:** Support for high-quality loading of JPEG and BMP formats.
* **Color Space Manipulation:** 
    * Precise extraction of individual Red, Green, and Blue (RGB) color channels.
    * Optimized Grayscale conversion algorithms.
* **Pixel Distribution Analysis:** Generation and visualization of histograms for grayscale images to analyze brightness and contrast.
* **Interactive UI:** A dedicated menu system for seamless image processing workflows.

## 🔍 Project Structure
* **`Form1.cs`**: The main interface managing the UI lifecycle and image processing triggers.
* **`Histogram.cs`**: Specialized logic for calculating and rendering image histograms.
* **`Program.cs`**: The entry point of the application.
* **`Properties/`**: Application resources and configuration settings.

## 🚀 Installation & Setup
1. **Clone the repository:**
   ```bash
   git clone [https://github.com/YourUsername/DIP-Project.git](https://github.com/YourUsername/DIP-Project.git)

Open the Solution: Launch DIP.sln in Visual Studio.

Dependencies: Ensure the OpenCV DLLs are present in the output directory (bin/Debug or bin/Release) for the application to function correctly.

Build: Use Visual Studio to build the solution in Debug or Release configuration.

📋 Usage
Run the application via Visual Studio or the generated .exe.

File > Open: Load an image file (JPEG or BMP).

Process Menu: Apply various DIP operations:

Color Channels: Extract individual R, G, or B channels.

Convert to Gray: Transform the image to grayscale.

Histogram: Generate the intensity histogram (Note: requires grayscale conversion first).

📂 Project Structure
Form1.cs: Main application form managing UI and processing logic.

Histogram.cs: Specialized logic for histogram generation and rendering.

Program.cs: Application entry point.

Properties/: Application resources and configuration settings.

🛠 Building
The output executable will be located in:
bin/Debug/DIP.exe or bin/Release/DIP.exe

⚖️ License & Contributing
This is an educational DIP application. Feel free to extend it with additional algorithms like edge detection or noise reduction.