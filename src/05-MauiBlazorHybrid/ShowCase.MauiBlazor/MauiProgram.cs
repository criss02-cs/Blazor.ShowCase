using Microsoft.Extensions.Logging;
using ShowCase.MauiBlazor.Services;
using ShowCase.Shared.Services;

namespace ShowCase.MauiBlazor;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Blazor Hybrid: aggiunge BlazorWebView e abilita i componenti Razor
        builder.Services.AddMauiBlazorWebView();

        // Servizi applicativi
        builder.Services.AddScoped<IWeatherService, WeatherService>();
        builder.Services.AddScoped<INativeDeviceService, NativeDeviceService>();

        // MAUI Essentials — già disponibili via dependency injection
        builder.Services.AddSingleton<IConnectivity>(Connectivity.Current);
        builder.Services.AddSingleton<IGeolocation>(Geolocation.Default);
        builder.Services.AddSingleton<IFileSystem>(FileSystem.Current);
        builder.Services.AddSingleton<IPreferences>(Preferences.Default);
        builder.Services.AddSingleton<IBattery>(Battery.Default);
        builder.Services.AddSingleton<IDeviceInfo>(DeviceInfo.Current);
        builder.Services.AddSingleton<IDeviceDisplay>(DeviceDisplay.Current);

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
