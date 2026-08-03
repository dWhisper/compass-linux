using System;
using System.IO;
using OpenCvSharp;

namespace AvaloniaSpike;

// Headless console path for Phase 0 spike validation, not part of the app proper.
static class CaptureTest
{
    public static void Run()
    {
        using var capture = new VideoCapture(0);
        if (!capture.IsOpened())
        {
            Console.WriteLine("FAIL: could not open camera index 0");
            return;
        }

        using var frame = new Mat();
        for (var i = 0; i < 10; i++)
        {
            capture.Read(frame);
        }

        if (frame.Empty())
        {
            Console.WriteLine("FAIL: empty frame returned");
            return;
        }

        var outPath = Path.Combine(AppContext.BaseDirectory, "capture-test-output.png");
        Cv2.ImWrite(outPath, frame);
        Console.WriteLine($"OK: captured {frame.Width}x{frame.Height} frame, wrote {outPath}");
    }
}
