using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MoviesMVC_MIST450.Models
{

    public class Movie
    {
        [Key]
        public int MovieId { get; set; }
        
        public string Title { get; set; } = string.Empty;

        public string Director { get; set; } = string.Empty;

        public string Rating { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        [DisplayName("Runtime (Minutes)")]
        public int RuntimeMinutes { get; set; }

        [DisplayName("Streaming Platform")]
        public string StreamingPlatform { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [DisplayName("Release Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ReleaseDate { get; set; } = DateTime.Now;  


    }
}
