namespace CinemaApp.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool Status { get; set; }
        public DateTime PublishDate { get; set; }
        public required string MainImg { get; set; }
        public List<Cinema> Cinemas { get; set; } 
        public List<Actor> Actors { get; set; }
        public List<Category> Categories { get; set; }
    }
}
