using CinemaApp.Models;

namespace CinemaApp.ViewModels
{
    public class CategoryVM
    {
        public Category Category { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
