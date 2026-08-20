using CinemaApp.Models;

namespace CinemaApp.ViewModels
{
    public class MovieVM
    {
        public Movie Movie { get; set; }
        public List<MovieSubImg> MovieSubImgs { get; set; }
        public List<Actor> Actors { get; set; }
        public List<Cinema> Cinemas { get; set; }
        public List<Category> Categories { get; set; }
    }
}
