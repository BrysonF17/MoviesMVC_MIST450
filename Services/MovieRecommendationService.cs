using System.Collections.Generic;
using System.Linq;
using MoviesMVC_MIST450.Models;

namespace MoviesMVC_MIST450.Services
{
    public class MovieRecommendationService : IMovieRecommendationService
    {
        public List<string> GetRecommendedGenres(WeatherData weather)
        {
            var genres = new List<string>();
            string condition = (weather.WeatherCondition ?? "").ToLowerInvariant();

            // Rainy weather -> cozy up with Mystery, Thriller, or Drama
            if (condition.Contains("rain") || condition.Contains("shower") || condition.Contains("drizzle"))
            {
                genres.AddRange(new[] { "Mystery", "Thriller", "Drama" });
            }
            // Snowy weather -> Fantasy, Romance, or Family/Adventure
            else if (condition.Contains("snow") || condition.Contains("sleet"))
            {
                genres.AddRange(new[] { "Fantasy", "Romance", "Adventure" });
            }
            // Stormy weather -> Horror or Thriller
            else if (condition.Contains("storm") || condition.Contains("thunder"))
            {
                genres.AddRange(new[] { "Horror", "Thriller", "Mystery" });
            }
            // Sunny or clear weather -> Adventure, Comedy, or Action
            else if (condition.Contains("sun") || condition.Contains("clear"))
            {
                genres.AddRange(new[] { "Adventure", "Comedy", "Science Fiction" });
            }
            // Cloudy or overcast weather -> Drama, Science Fiction, or Mystery
            else if (condition.Contains("cloud") || condition.Contains("overcast"))
            {
                genres.AddRange(new[] { "Drama", "Science Fiction", "Mystery" });
            }
            // Default fallback
            else
            {
                genres.AddRange(new[] { "Drama", "Adventure", "Comedy" });
            }

            // Temperature-based refinements
            if (weather.Temperature >= 85)
            {
                genres.Add("Comedy");
                genres.Add("Adventure");
            }
            else if (weather.Temperature <= 32)
            {
                genres.Add("Fantasy");
                genres.Add("Horror");
            }

            return genres.Distinct().ToList();
        }
    }
}
