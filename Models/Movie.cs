using System.ComponentModel.DataAnnotations;

namespace MoviesManager.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(50)]
        public string? Director { get; set; }

        [StringLength(50)]
        public string? Genre { get; set; }

        [Range(1888, 2100)]
        public int ReleaseYear { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }
    }
}