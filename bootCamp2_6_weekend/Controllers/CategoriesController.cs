using bootCamp2_6_weekend.Data;
using bootCamp2_6_weekend.Models;
using Microsoft.AspNetCore.Mvc;

namespace bootCamp2_6_weekend.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // LIST
        public IActionResult Index()
        {
            IEnumerable<Category> categories = _context.Categories.ToList();
            return View(categories);
        }

        // API-style list (optional)
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            IEnumerable<Category> categories = _context.Categories.ToList();
            return Ok(categories);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var category = _context.Categories.Find(id);
            return View(category);                  // pass model to view
        }

        [HttpPost]
        public IActionResult Edit(Category category) // bind posted fields (Id, Name, Description)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var category = _context.Categories.Find(id);
            return View(category);                  // pass model to view
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id) // avoid method name clash
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
