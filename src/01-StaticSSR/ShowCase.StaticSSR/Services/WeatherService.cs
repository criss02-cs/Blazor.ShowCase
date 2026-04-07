using ShowCase.Shared.Models;
using ShowCase.Shared.Services;

namespace ShowCase.StaticSSR.Services;

public class WeatherService : IWeatherService
{
    private static readonly string[] Summaries =
        ["Gelido", "Fresco", "Mite", "Caldo", "Afoso", "Torrido"];

    public async Task<IEnumerable<WeatherForecast>> GetForecastsAsync(int count = 5)
    {
        await Task.Delay(1500); // simula latenza DB/API
        var rng = new Random();
        return Enumerable.Range(1, count).Select(i =>
            new WeatherForecast(
                DateOnly.FromDateTime(DateTime.Now.AddDays(i)),
                rng.Next(-10, 40),
                Summaries[rng.Next(Summaries.Length)]
            ));
    }
}
