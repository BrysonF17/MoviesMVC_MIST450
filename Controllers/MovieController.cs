using System.Linq;
using MoviesMVC_MIST450.Models;
using MoviesMVC_MIST450.Data;
using Microsoft.AspNetCore.Mvc;

namespace MoviesMVC_MIST450.Controllers
{
    public class MovieController : Controller
    {
        private MoviesDBContext _context;

        public MovieController(MoviesDBContext context) //dependency injection of the database context
        {
            _context = context;
        }
        public IActionResult Index(string? searchTerm, string? director, string? Genre, DateTime? ReleasedDate) //GET method to display the list of movies
        {
            //var movieList = _context.Movies.ToList(); //fetch all the movies from the database and store them in a list
            //return View(movieList); //pass the list to the view

            var movie = _context.Movies.AsQueryable(); //fetch all the movies from the database and store them in a list
            if (!string.IsNullOrWhiteSpace(searchTerm)) //check if the search term is null or empty
            {
                movie = movie.Where(m => m.Title.Contains(searchTerm) || //filter the movies based on the search term
                m.Director.Contains(searchTerm) || //filter the movies based on the search term
                m.Genre.Contains(searchTerm)); //filter the movies based on the search term
            }


            if (!string.IsNullOrWhiteSpace(director)) //check if the director is null or empty
            {
                movie = movie.Where(m => m.Director.Contains(director)); //filter the movies based on the director
            }

            if (!string.IsNullOrWhiteSpace(Genre)) //check if the genre is null or empty
            {
                movie = movie.Where(m => m.Genre.Contains(Genre)); //filter the movies based on the genre
            }

            if (!string.IsNullOrWhiteSpace(Request.Query["ReleasedAfter"])) //check if the released after date is null or empty
            {
                var ReleasedAfter = DateTime.Parse(Request.Query["ReleasedAfter"]); //parse the released after date from the query string
                movie = movie.Where(m => m.ReleaseDate >= ReleasedAfter); //filter the movies based on the released after date
            }


            //keep the user input values to be displayed on the page
            ViewData["searchTerm"] = searchTerm;
            ViewData["director"] = director;
            ViewData["Genre"] = Genre;
            ViewData["ReleasedDate"] = ReleasedDate?.ToString("yyyy-MM-dd");



            return View(movie.ToList()); //pass the list to the view
        }

        [HttpGet]
        public IActionResult AddMovie() //GET method to display the form for adding a new movie
        {
            return View(); //returns a blank form to the user
        }

        [HttpPost]
        public IActionResult AddMovie(Movie movieObj)
        {
            _context.Movies.Add(movieObj); //add the new movie to the database context
            _context.SaveChanges(); //save the changes to the database
            return RedirectToAction("Index"); //redirect to the index page
        }


        public IActionResult Details(int id) //GET method to display the details of a specific movie
        {
            var movie = _context.Movies.Find(id); //find the movie in the database using the id
            return View(movie); //pass the movie object to the view
        }

        [HttpGet]
        public IActionResult Edit(int id) //Get method to display the form for editing a specific movie
        {
            var retrieveMovie = _context.Movies.Find(id); //find the movie in the database using the id
            return View(retrieveMovie); //pass the movie object to the view
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("MovieId,Title,Director,Rating,Genre,RuntimeMinutes,StreamingPlatform,ReleaseDate")] Movie updatedMovie)
        {
            //talk to the database and save the data the user provided in the form
            if (ModelState.IsValid) //check if the model state is valid
            {
                _context.Movies.Update(updatedMovie); //update the movie in the database context
                _context.SaveChanges(); //save the changes to the database
            }
            return RedirectToAction("Index"); //redirect to the index page
        }


        public IActionResult Delete(int id) //Method to delete a movie from the database
        {
            var deleteMovie = _context.Movies.Find(id); //find the movie in the database using the id
            return View(deleteMovie); //pass the movie object to the view
        }


        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirm(int id) //Method to confirm the deletion of a movie from the database
        {
            var deleteMovie = _context.Movies.Find(id); //finding the movie within the database
            _context.Movies.Remove(deleteMovie); //removing the movie from the database context
            _context.SaveChanges(); //saving the changes to the database
            return RedirectToAction("Index"); //redirecting to the index page
        }



    }
}