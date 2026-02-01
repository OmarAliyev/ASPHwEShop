using Microsoft.AspNetCore.Mvc;
using WebApplication5.Context;
using WebApplication5.Models.Entities;

namespace WebApplication5.Controllers
{
    public class CategoryController : Controller
    {
        public EshopDbContext _context;

        public CategoryController(EshopDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CreateCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        public IActionResult DeleteCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction("GetAllCategories");
        }
    }
}
