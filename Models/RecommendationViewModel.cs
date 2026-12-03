using System.Collections.Generic;

namespace MoviesMVC_MIST450.Models
{
    public class RecommendationViewModel
    {
        public WeatherData Weather { get; set; } = new();
        public List<string> RecommendedGenres { get; set; } = new();
        public List<Movie> RecommendedMovies { get; set; } = new();
        public string SelectedCity { get; set; } = string.Empty;
    }
}
