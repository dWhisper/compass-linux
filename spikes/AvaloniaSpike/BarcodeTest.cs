using System;
using SkiaSharp;
using ZXing;
using ZXing.SkiaSharp;

namespace AvaloniaSpike;

// Headless console path for Phase 0 spike validation, not part of the app proper.
static class BarcodeTest
{
    public static void Run()
    {
        const string payload = "COMPASS-PHASE0-SPIKE-12345";

        var writer = new BarcodeWriter
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new ZXing.Common.EncodingOptions { Width = 300, Height = 300, Margin = 1 }
        };

        using SKBitmap encoded = writer.Write(payload);
        Console.WriteLine($"Encoded QR bitmap: {encoded.Width}x{encoded.Height}");

        var reader = new BarcodeReader
        {
            Options = new ZXing.Common.DecodingOptions { TryHarder = true }
        };

        Result? result = reader.Decode(encoded);

        if (result is null)
        {
            Console.WriteLine("FAIL: decode returned null");
            return;
        }

        Console.WriteLine(result.Text == payload
            ? $"OK: round-tripped '{result.Text}' via SkiaSharp binding, no System.Drawing involved"
            : $"FAIL: decoded text mismatch, got '{result.Text}'");
    }
}
