using DemoCompanion.App;
using DemoCompanion.App.DI;
using DemoCompanionApp.Services.http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace DemoCompanionApp;

public static class MauiProgram
{public static IServiceProvider ServiceProvider { get; private set; }
	public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        

        using var stream = FileSystem.OpenAppPackageFileAsync("appsettings.json").Result;
        var config = new ConfigurationBuilder()
            .AddJsonStream(stream)
            .Build();

        var apiUrl = config["ApiUrl"];
        if (string.IsNullOrWhiteSpace(apiUrl))
            throw new InvalidOperationException("ApiUrl is missing from configuration.");

        HttpClientConfigurator.Configure(builder.Services, apiUrl);

        builder
       .UseMauiApp<App>()
       .ConfigureFonts(fonts =>
       {
           fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
           fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
       });

        builder.Services.AddPages();
        builder.Services.AddServices();
        builder.Services.AddViewModels();
        builder.Services.AddTransient<AppShell>();
        builder.Services.AddTransient<LoginShell>();


#if DEBUG
        builder.Logging.AddDebug();
#endif

        EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.Background = null;
#endif
        });

        PickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.Background = null;
#endif
        });

        DatePickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.Background = null;
#endif
        });

        TimePickerHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.Background = null;
#endif
        });


        //return builder.Build();
        var app = builder.Build();
        ServiceProvider = app.Services; 
        return app;
    }
}
