namespace CinemaApp.Models
{
    public class Cinema
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Img { get; set; }
        public required string Address { get; set; }
        public List<Movie> Movies { get; set; }
    }
}
