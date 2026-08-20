using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Areas.Admin.Controllers
{
    public class CinemaController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult CinemaV()
        {
            var cinemas = _context.Cinemas.AsQueryable();
            return View(cinemas.AsEnumerable());
        }
        [HttpGet]
        public IActionResult AddCinema()
        {
            var movies = _context.Movies.ToList();
            return View(new CinemaVM()
            {
                Movies = movies,
            });
        }
        [HttpPost]
        public IActionResult AddCinema(Cinema cinema, IFormFile ImageFile)
        {
            if (ImageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\cinema_main_images\\", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                cinema.Img = fileName;
            }
            _context.Cinemas.Add(cinema);
            _context.SaveChanges();
            return RedirectToAction(nameof(CinemaV));
        }
        [HttpGet]
        public IActionResult UpdateCinema(int id)
        {
            var cinemas = _context.Cinemas
                .Include(c => c.Movies)
                .FirstOrDefault(c => c.Id == id);

            var Movies = _context.Movies.ToList();
                
            return View(new CinemaVM()
            {
                Cinema = cinemas,
                Movies = Movies
            });
        }
        [HttpPost]
        public IActionResult UpdateCinema(Cinema cinema, IFormFile ImageFile, int[] MovieIds)
        {
            var existingCinema = _context.Cinemas
                .Include(c => c.Movies)
                .First(m => m.Id == cinema.Id);

            existingCinema.Name = cinema.Name;

            if (ImageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\cinema_main_images\\", fileName);
                using var stream = System.IO.File.Create(filePath);
                ImageFile.CopyTo(stream);
                existingCinema.Img = fileName;
            }

            existingCinema.Movies = _context.Movies.Where(m => MovieIds.Contains(m.Id)).ToList();

            _context.SaveChanges();
            return RedirectToAction(nameof(CinemaV));
        }

        public IActionResult Delete(int id)
        {
            var cinema = _context.Cinemas.FirstOrDefault(c => c.Id == id);
            if (cinema == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\cinema_main_images\\", cinema.Img);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            _context.Cinemas.Remove(cinema);
            _context.SaveChanges();
            return RedirectToAction(nameof(CinemaV));
        }

    }
}
