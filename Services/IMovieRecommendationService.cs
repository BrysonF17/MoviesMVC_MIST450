using System.Collections.Generic;
using MoviesMVC_MIST450.Models;

namespace MoviesMVC_MIST450.Services
{
    public interface IMovieRecommendationService
    {
        List<string> GetRecommendedGenres(WeatherData weather);
    }
}
