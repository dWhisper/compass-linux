using Avalonia;
using System;

namespace AvaloniaSpike;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--capture-test")
        {
            CaptureTest.Run();
            return;
        }

        if (args.Length > 0 && args[0] == "--barcode-test")
        {
            BarcodeTest.Run();
            return;
        }

        if (args.Length > 0 && args[0] == "--icon-coverage-test")
        {
            IconCoverageTest.Run();
            return;
        }

        if (args.Length > 0 && args[0] == "--image-pipeline-test")
        {
            ImagePipelineTest.Run();
            return;
        }

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
