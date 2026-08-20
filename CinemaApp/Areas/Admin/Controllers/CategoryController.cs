namespace CinemaApp.Areas.Admin.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult CategoryV()
        {
            var categories = _context.Categories.AsQueryable();
            return View(categories.AsEnumerable());
        }
        [HttpGet]
        public IActionResult CreateCategory()
        {
            var movies = _context.Movies.ToList();
            return View(new CategoryVM()
            {
                Movies = movies,
            });
        }
        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(CategoryV));
        }
        [HttpGet]
        public IActionResult UpdateCategory(int id)
        {
            var category = _context.Categories.Include(c=>c.Movies).FirstOrDefault(c => c.Id == id);
            var movies = _context.Movies.ToList();
            return View(new CategoryVM()
            {
                Category = category,
                Movies = movies,

            });
        }
        [HttpPost]
        public IActionResult UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(CategoryV));
        }
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            
            _context.Categories.Remove(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(CategoryV));
        }
    }
}
