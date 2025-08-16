using System.ComponentModel.DataAnnotations;

namespace tarea2.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Director { get; set; }
        [Required]
        public int Year { get; set; }
        [Required]
        public string Category { get; set; }
    }

    public class MovieCategory
    {
        public string Name { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
