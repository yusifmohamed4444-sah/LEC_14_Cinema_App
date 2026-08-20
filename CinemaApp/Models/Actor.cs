using System.ComponentModel.DataAnnotations;

namespace CinemaApp.Models
{
    public class Actor
    {
        public int Id { get; set; }
        [MinLength(3)]
        public required string Name { get; set; }
        public int Age { get; set; }
        public required string Img { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
