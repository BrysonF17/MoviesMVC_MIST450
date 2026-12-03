using System;
using MoviesMVC_MIST450.Models;
using Microsoft.EntityFrameworkCore;

namespace MoviesMVC_MIST450.Data
{
    public class MoviesDBContext : DbContext
    {
        public MoviesDBContext(DbContextOptions<MoviesDBContext> options) : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1,
                    Title = "The Hangover",
                    Director = "Todd Phillips",
                    Rating = "R",
                    Genre = "Comedy",
                    RuntimeMinutes = 100,
                    StreamingPlatform = "HBO Max",
                    ReleaseDate = new DateTime(2009, 6, 28)
                },
                new Movie
                {
                    MovieId = 2,
                    Title = "Batman: The Dark Knight",
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Genre = "Action",
                    RuntimeMinutes = 152,
                    StreamingPlatform = "Max",
                    ReleaseDate = new DateTime(2008, 7, 18)
                },
                new Movie
                {
                    MovieId = 3,
                    Title = "Home Alone",
                    Director = "Chris Columbus",
                    Rating = "PG",
                    Genre = "Comedy",
                    RuntimeMinutes = 102,
                    StreamingPlatform = "Max",
                    ReleaseDate = new DateTime(1990, 11, 9)
                },
                new Movie
                {
                    MovieId = 4,
                    Title = "Spider-Man into the Spider-Verse",
                    Director = "Bob Persichetti, Peter Ramsey, Rodney Rothman",
                    Rating = "PG",
                    Genre = "Animation",
                    RuntimeMinutes = 147,
                    StreamingPlatform = "Sony Crackle",
                    ReleaseDate = new DateTime(2006, 12, 8)
                },
                new Movie
                {
                    MovieId = 5,
                    Title = "The Shining",
                    Director = "Stanley Kubrick",
                    Rating = "R",
                    Genre = "Horror",
                    RuntimeMinutes = 146,
                    StreamingPlatform = "Max",
                    ReleaseDate = new DateTime(1980, 5, 23)
                },
                new Movie
                {
                    MovieId = 6,
                    Title = "Twister",
                    Director = "Jan de Bont",
                    Rating = "PG-13",
                    Genre = "Thriller",
                    RuntimeMinutes = 113,
                    StreamingPlatform = "Prime Video",
                    ReleaseDate = new DateTime(1996, 5, 10)
                },
                new Movie
                {
                    MovieId = 7,
                    Title = "100 Meters Hyakuemu",
                    Director = "Yoji Yamada",
                    Rating = "PG",
                    Genre = "Sports",
                    RuntimeMinutes = 120,
                    StreamingPlatform = "Netflix",
                    ReleaseDate = new DateTime(2018, 3, 10)
                },
                new Movie
                {
                    MovieId = 8,
                    Title = "A Silent Voice",
                    Director = "Yuki Kajiura",
                    Rating = "PG-13",
                    Genre = "Romance",
                    RuntimeMinutes = 130,
                    StreamingPlatform = "Netflix",
                    ReleaseDate = new DateTime(2016, 9, 17)
                },
                new Movie
                {
                    MovieId = 9,
                    Title = "Interstellar",
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Genre = "Science Fiction",
                    RuntimeMinutes = 169,
                    StreamingPlatform = "Paramount+",
                    ReleaseDate = new DateTime(2014, 11, 7)
                },
                new Movie
                {
                    MovieId = 10,
                    Title = "Ready Player One",
                    Director = "Steven Spielberg",
                    Rating = "PG-13",
                    Genre = "Science Fiction",
                    RuntimeMinutes = 140,
                    StreamingPlatform = "HBO Max",
                    ReleaseDate = new DateTime(2018, 3, 29)
                },
                new Movie
                {
                    MovieId = 11,
                    Title = "Breakfast Club",
                    Director = "John Hughes",
                    Rating = "R",
                    Genre = "Drama",
                    RuntimeMinutes = 97,
                    StreamingPlatform = "HBO Max",
                    ReleaseDate = new DateTime(1985, 2, 15)
                },
                new Movie
                {
                    MovieId = 12,
                    Title = "Charlie and the Chocolate Factory",
                    Director = "Tim Burton",
                    Rating = "PG",
                    Genre = "Family",
                    RuntimeMinutes = 100,
                    StreamingPlatform = "HBO Max",
                    ReleaseDate = new DateTime(2005, 7, 15)
                }
            );
        }
    }
}
