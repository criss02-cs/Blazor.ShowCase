using ShowCase.Shared.Models;
using ShowCase.Shared.Services;

namespace ShowCase.MauiBlazor.Services;

/// <summary>
/// Implementazione locale del servizio meteo per MAUI.
/// In un'app reale farebbe una chiamata HTTP a un'API.
/// </summary>
public class WeatherService : IWeatherService
{
    private static readonly string[] Summaries =
        ["Gelido", "Fresco", "Mite", "Caldo", "Afoso", "Torrido"];

    public async Task<IEnumerable<WeatherForecast>> GetForecastsAsync(int count = 5)
    {
        await Task.Delay(300);
        var rng = new Random();
        return Enumerable.Range(1, count).Select(i =>
            new WeatherForecast(
                DateOnly.FromDateTime(DateTime.Now.AddDays(i)),
                rng.Next(-10, 40),
                Summaries[rng.Next(Summaries.Length)]
            ));
    }
}
