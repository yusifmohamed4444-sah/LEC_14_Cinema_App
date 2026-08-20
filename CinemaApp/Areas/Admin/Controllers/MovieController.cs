using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Areas.Admin.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult MovieV()
        {
            var movies = _context.Movies.AsQueryable();

            return View(movies.AsEnumerable());
        }
        [HttpGet]
        public IActionResult CreateMovie()
        {
            var movieSubImg = _context.MovieSubImgs.ToList();
            var cinemas = _context.Cinemas.ToList();
            var categories = _context.Categories.ToList();
            var actors = _context.Actors.ToList();
            return View(new MovieVM()
            {
                MovieSubImgs = movieSubImg,
                Cinemas = cinemas,
                Categories = categories,
                Actors = actors
            });
        }
        [HttpPost]
        public IActionResult CreateMovie(Movie movie, IFormFile ImageFile, List<IFormFile> SubImageFiles)
        {
            if (ImageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\movie_main_images\\", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                movie.MainImg = fileName;
            }
            var savedmovie = _context.Movies.Add(movie);
            _context.SaveChanges();

            if (SubImageFiles != null && SubImageFiles.Count > 0)
            {
                foreach (var image in SubImageFiles)
                {
                    if (image != null)
                    {
                        var fileName = Guid.NewGuid().ToString() + "-" + image.FileName;
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\movie_sub_images\\", fileName);
                        using (var stream = System.IO.File.Create(filePath))
                        {
                            image.CopyTo(stream);
                        }
                        _context.MovieSubImgs.Add(new MovieSubImg()
                        {
                            MovieId = savedmovie.Entity.Id,
                            Img = fileName
                        });

                    }
                }
            }
            //_context.Movies.Add(movie);
            _context.SaveChanges();
            return RedirectToAction(nameof(MovieV));
        }
        [HttpGet]
        public IActionResult UpdateMovie(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Categories)
                .Include(m => m.Cinemas)
                .Include(m => m.Actors)
                .FirstOrDefault(m => m.Id == id);

            var movieSubImgs = _context.MovieSubImgs.Where(ms=>ms.MovieId == id).ToList();
            var categories = _context.Categories.ToList();
            var cinemas = _context.Cinemas.ToList();
            var actors = _context.Actors.ToList();
            return View(new MovieVM()
            {
                Movie = movie,
                MovieSubImgs = movieSubImgs,
                Cinemas = cinemas,
                Categories = categories,
                Actors = actors
            });
        }
        [HttpPost]
        public IActionResult UpdateMovie(Movie movie, IFormFile ImageFile, List<IFormFile> SubImageFiles,
        int CinemaId, int[] CategoryIds, int[] ActorIds)
        {
            var existingMovie = _context.Movies
                .Include(m => m.Cinemas)
                .Include(m => m.Categories)
                .Include(m => m.Actors)
                .First(m => m.Id == movie.Id);

            existingMovie.Title = movie.Title;
            existingMovie.Description = movie.Description;
            existingMovie.Price = movie.Price;
            existingMovie.PublishDate = movie.PublishDate;

            if (ImageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\movie_main_images\\", fileName);
                using var stream = System.IO.File.Create(filePath);
                ImageFile.CopyTo(stream);
                existingMovie.MainImg = fileName;
            }

            existingMovie.Cinemas = _context.Cinemas.Where(c => c.Id == CinemaId).ToList();
            existingMovie.Categories = _context.Categories.Where(c => CategoryIds.Contains(c.Id)).ToList();
            existingMovie.Actors = _context.Actors.Where(a => ActorIds.Contains(a.Id)).ToList();

            _context.SaveChanges();
            return RedirectToAction(nameof(MovieV));
        }
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return RedirectToAction(nameof(MovieV));

            var mainImgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\movie_main_images\\", movie.MainImg ?? "");
            if (System.IO.File.Exists(mainImgPath))
                System.IO.File.Delete(mainImgPath);

            var subImgs = _context.MovieSubImgs.Where(ms => ms.MovieId == id).ToList();
            foreach (var sub in subImgs)
            {
                var subPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\movie_sub_images\\", sub.Img);
                if (System.IO.File.Exists(subPath))
                    System.IO.File.Delete(subPath);
            }
            _context.MovieSubImgs.RemoveRange(subImgs);

            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return RedirectToAction(nameof(MovieV));
        }
    }
}
