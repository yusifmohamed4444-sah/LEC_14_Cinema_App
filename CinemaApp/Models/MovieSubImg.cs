namespace CinemaApp.Models
{
    public class MovieSubImg
    {
        public int Id { get; set; }
        public required string Img { get; set; }
        public Movie Movie { get; set; }
        public int MovieId { get; set; }
    }
}
