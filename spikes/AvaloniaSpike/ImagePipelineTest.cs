using System;
using System.IO;
using ImageMagick;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using SkiaSharp;

namespace AvaloniaSpike;

// Headless console path for Phase 0 spike validation, not part of the app proper.
static class ImagePipelineTest
{
    public static void Run()
    {
        var pdfPath = Path.Combine(Path.GetTempPath(), "compass-spike-test.pdf");

        using (var writer = new PdfWriter(pdfPath))
        using (var pdf = new PdfDocument(writer))
        {
            var doc = new Document(pdf);
            doc.Add(new Paragraph("COMPASS Phase 0 spike - PDF render test"));
        }
        Console.WriteLine($"OK: generated test PDF via iText at {pdfPath}");

        using SKBitmap pageBitmap = PDFtoImage.Conversion.ToImage(File.ReadAllBytes(pdfPath), page: 0);
        Console.WriteLine($"OK: rendered PDF page via PDFtoImage: {pageBitmap.Width}x{pageBitmap.Height}, no System.Drawing involved");

        using var skData = pageBitmap.Encode(SKEncodedImageFormat.Png, 100);
        using var magickImage = new MagickImage(skData.ToArray());
        magickImage.Resize(200, 0);
        magickImage.ToByteArray(MagickFormat.Png);
        Console.WriteLine($"OK: Magick.NET resized the rendered page to {magickImage.Width}x{magickImage.Height}, no System.Drawing involved");
        Console.WriteLine("(loading into an Avalonia Bitmap is skipped here - that requires the Avalonia platform subsystem, " +
                           "which only exists inside the running GUI app, already proven working via --capture-test and --barcode-test)");

        File.Delete(pdfPath);
    }
}
