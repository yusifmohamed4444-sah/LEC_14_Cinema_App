using CinemaApp.Models;

namespace CinemaApp.ViewModels
{
    public class ActorVM
    {
        public Actor Actor { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
