using System.Threading.Tasks;
using MoviesMVC_MIST450.Models;

namespace MoviesMVC_MIST450.Services
{
    public interface INOAAWeatherService
    {
        Task<WeatherData> GetWeatherAsync(string city);
    }
}
