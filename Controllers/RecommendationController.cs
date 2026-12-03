using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MoviesMVC_MIST450.Data;
using MoviesMVC_MIST450.Models;
using MoviesMVC_MIST450.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MoviesMVC_MIST450.Controllers
{
    public class RecommendationController : Controller
    {
        private readonly MoviesDBContext _context;
        private readonly INOAAWeatherService _weatherService;
        private readonly IMovieRecommendationService _movieService;

        public RecommendationController(
            MoviesDBContext context,
            INOAAWeatherService weatherService,
            IMovieRecommendationService movieService)
        {
            _context = context;
            _weatherService = weatherService;
            _movieService = movieService;
        }

        // GET: Recommendation/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: Recommendation/Results
        [HttpPost]
        public async Task<IActionResult> Results(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                ModelState.AddModelError("city", "Please enter a city.");
                return View("Index");
            }

            try
            {
                // Step 1: Retrieve live NOAA weather information
                WeatherData weather = await _weatherService.GetWeatherAsync(city);

                // Step 2: Determine recommended movie genres based on weather
                List<string> genres = _movieService.GetRecommendedGenres(weather);

                // Step 3: Retrieve matching movies from SQLite database
                List<Movie> movies = await _context.Movies
                    .Where(m => genres.Contains(m.Genre))
                    .ToListAsync();

                // Step 4: Build ViewModel
                var viewModel = new RecommendationViewModel
                {
                    Weather = weather,
                    SelectedCity = city,
                    RecommendedGenres = genres,
                    RecommendedMovies = movies
                };

                // Step 5: Display results
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("city", $"Unable to retrieve recommendations: {ex.Message}");
                return View("Index");
            }
        }
    }
}
