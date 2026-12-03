using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MoviesMVC_MIST450.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Director = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RuntimeMinutes = table.Column<int>(type: "int", nullable: false),
                    StreamingPlatform = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.MovieId);
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "MovieId", "Director", "Genre", "Rating", "ReleaseDate", "RuntimeMinutes", "StreamingPlatform", "Title" },
                values: new object[,]
                {
                    { 1, "Todd Phillips", "Comedy", "R", new DateTime(2009, 6, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 100, "HBO Max", "The Hangover" },
                    { 2, "Christopher Nolan", "Action", "PG-13", new DateTime(2008, 7, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 152, "Max", "Batman: The Dark Knight" },
                    { 3, "Chris Columbus", "Comedy", "PG", new DateTime(1990, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 102, "Max", "Home Alone" },
                    { 4, "Bob Persichetti, Peter Ramsey, Rodney Rothman", "Animation", "PG", new DateTime(2006, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 147, "Sony Crackle", "Spider-Man into the Spider-Verse" },
                    { 5, "Stanley Kubrick", "Horror", "R", new DateTime(1980, 5, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), 146, "Max", "The Shining" },
                    { 6, "Jan de Bont", "Thriller", "PG-13", new DateTime(1996, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 113, "Prime Video", "Twister" },
                    { 7, "Yoji Yamada", "Sports", "PG", new DateTime(2018, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 120, "Netflix", "100 Meters Hyakuemu" },
                    { 8, "Yuki Kajiura", "Romance", "PG-13", new DateTime(2016, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 130, "Netflix", "A Silent Voice" },
                    { 9, "Christopher Nolan", "Science Fiction", "PG-13", new DateTime(2014, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 169, "Paramount+", "Interstellar" },
                    { 10, "Steven Spielberg", "Science Fiction", "PG-13", new DateTime(2018, 3, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), 140, "HBO Max", "Ready Player One" },
                    { 11, "John Hughes", "Drama", "R", new DateTime(1985, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 97, "HBO Max", "Breakfast Club" },
                    { 12, "Tim Burton", "Family", "PG", new DateTime(2005, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 100, "HBO Max", "Charlie and the Chocolate Factory" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}
