using System.ComponentModel.DataAnnotations;

namespace CinemaApp.Models
{
    public class Category
    {
        public int Id { get; set; }
        [MinLength(3)]
        public required string Name { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
