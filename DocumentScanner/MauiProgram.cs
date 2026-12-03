using DocumentScanner.Interfaces;
using DocumentScanner.Services;
using DocumentScanner.ViewModels;
using DocumentScanner.Views;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using DocumentScanner.ViewModels;
using DocumentScanner.Views;

namespace DocumentScanner
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            builder.Services.AddSingleton<ICaptureService, MediaPickerCaptureService>();
            builder.Services.AddSingleton<IDocumentStorage, FileDocumentStorage>();
            builder.Services.AddSingleton<IDocumentRepository, InMemoryDocumentRepository>();
            builder.Services.AddTransient<DocumentsViewModel>();
            builder.Services.AddTransient<DocumentsPage>();
            return builder.Build();
        }
    }
}
