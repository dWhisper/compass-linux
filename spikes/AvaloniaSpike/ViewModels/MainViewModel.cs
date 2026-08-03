using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OpenCvSharp;

namespace AvaloniaSpike.ViewModels;

public class SampleTag(string name, string color)
{
    public string Name { get; } = name;
    public string Color { get; } = color;
}

public class SampleBook(string title, string coverColor, IReadOnlyList<SampleTag> tags)
{
    public string Title { get; } = title;
    public string CoverColor { get; } = coverColor;
    public IReadOnlyList<SampleTag> Tags { get; } = tags;
}

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Welcome to Avalonia!";

    public ObservableCollection<string> Tags { get; } =
        new(["Adventure", "Monsters", "Setting/Lore", "Homebrew", "Official"]);

    // Colors sampled directly from the real WPF app's tag pills in Card/Home layout screenshots.
    public ObservableCollection<SampleBook> SampleBooks { get; } =
    [
        new("Lancer Core Rulebook", "#8B3A3A",
            [new SampleTag("Adventure", "#1FB6A6"), new SampleTag("Rules", "#D6455C")]),
        new("Numenera - Discovery", "#3A4A6B",
            [new SampleTag("Adventure", "#1FB6A6"), new SampleTag("Lore", "#B23FD6"),
             new SampleTag("Monsters", "#D63FA8"), new SampleTag("Rules", "#D6455C")]),
        new("Symbaroum Core Rulebook", "#4A3A2A",
            [new SampleTag("Lore", "#B23FD6"), new SampleTag("Monsters", "#D63FA8")]),
        new("Dishonored", "#2A2A3A",
            [new SampleTag("Adventure", "#1FB6A6")]),
    ];

    [ObservableProperty]
    public partial Bitmap? CapturedFrame { get; set; }

    [ObservableProperty]
    public partial string StatusText { get; set; } = "Press Capture to grab a frame from /dev/video0";

    [RelayCommand]
    private void CaptureFrame()
    {
        try
        {
            using var capture = new VideoCapture(0);
            if (!capture.IsOpened())
            {
                StatusText = "Could not open camera (index 0)";
                return;
            }

            using var frame = new Mat();
            // first frame off a fresh capture is often black/stale, warm it up
            for (var i = 0; i < 5; i++)
            {
                capture.Read(frame);
            }

            if (frame.Empty())
            {
                StatusText = "Camera opened but returned an empty frame";
                return;
            }

            Cv2.ImEncode(".png", frame, out var pngBytes);
            using var ms = new System.IO.MemoryStream(pngBytes);
            CapturedFrame = new Bitmap(ms);
            StatusText = $"Captured frame: {frame.Width}x{frame.Height}, no System.Drawing involved";
        }
        catch (Exception ex)
        {
            StatusText = $"Capture failed: {ex.Message}";
        }
    }
}
