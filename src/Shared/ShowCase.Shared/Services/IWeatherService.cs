using ShowCase.Shared.Models;

namespace ShowCase.Shared.Services;

public interface IWeatherService
{
    Task<IEnumerable<WeatherForecast>> GetForecastsAsync(int count = 5);
}
