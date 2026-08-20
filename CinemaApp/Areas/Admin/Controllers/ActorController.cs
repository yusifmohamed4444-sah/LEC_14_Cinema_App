using CinemaApp.DataAccess;
using CinemaApp.Models;
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Areas.Admin.Controllers
{
    public class ActorController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult ActorV()
        {
            var actors = _context.Actors.AsQueryable();
            return View(actors.AsEnumerable());
        }
        [HttpGet]
        public IActionResult CreateActor()
        {
            var movies = _context.Movies.ToList();
            return View(new ActorVM()
            {
                Movies = movies,
            });
        }
        [HttpPost]
        public IActionResult CreateActor(Actor actor, IFormFile ImageFile)
        {
            if (ImageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\actor_main_images\\", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    ImageFile.CopyTo(stream);
                }
                actor.Img = fileName;
            }
            _context.Actors.Add(actor);
            _context.SaveChanges();
            return RedirectToAction(nameof(ActorV));
        }
        [HttpGet]
        public IActionResult UpdateActor(int id)
        {
            var actors = _context.Actors
                .Include(a => a.Movies)
                .FirstOrDefault(a => a.Id == id);

            var Movies = _context.Movies.ToList();

            return View(new ActorVM()
            {
                Actor = actors,
                Movies = Movies
            });
        }
        [HttpPost]
        public IActionResult UpdateActor(Actor actor, IFormFile ImageFile, int[] MovieIds)
        {
            var existingActor = _context.Actors
               .Include(a => a.Movies)
               .First(a => a.Id == actor.Id);

            existingActor.Name = actor.Name;

            if (ImageFile != null)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + ImageFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\actor_main_images\\", fileName);
                using var stream = System.IO.File.Create(filePath);
                ImageFile.CopyTo(stream);
                existingActor.Img = fileName;
            }

            existingActor.Movies = _context.Movies.Where(m => MovieIds.Contains(m.Id)).ToList();

            _context.SaveChanges();
            return RedirectToAction(nameof(ActorV));
        }
        public IActionResult Delete(int id)
        {
            var actor = _context.Actors.FirstOrDefault(a => a.Id == id);
            if (actor == null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Images\\cinema_main_images\\", actor.Img);

            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            _context.Actors.Remove(actor);
            _context.SaveChanges();
            return RedirectToAction(nameof(ActorV));
        }
    }
}
