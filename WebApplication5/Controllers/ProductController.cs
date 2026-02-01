using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication5.Context;
using WebApplication5.Models.Entities;

namespace WebApplication5.Controllers
{
    public class ProductController : Controller
    {
        public EshopDbContext _context;

        public ProductController(EshopDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult CreateProduct()
        {
            ViewBag.Categories = _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();

            return View();
        }
        [HttpPost]
        public IActionResult CreateProduct(Product product)
        {
            ViewBag.Categories = _context.Categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToList(); ;
            _context.Products.Add(product);
            _context.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _context.Products
                                   .Include(p => p.Category)
                                   .ToList();
            return View(products);
        }

        [HttpGet]
        public IActionResult EditById()
        {
            return View();
        }


        [HttpPost]
        public IActionResult EditById(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                ViewBag.Error = "Product tapılmadı";
                return View();
            }

            return RedirectToAction("EditProduct", new { id });
        }


        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();


            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }


        [HttpPost]
        public IActionResult EditProduct(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();

            return RedirectToAction("GetAllProducts");
        }

        [HttpGet]
        public IActionResult DeleteById()
        {
            return View();
        }


        [HttpPost]
        public IActionResult DeleteById(int id)
        {
            var product = _context.Products.Find(id);

            if (product == null)
            {
                ViewBag.Error = "Product tapılmadı";
                return View();
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return RedirectToAction("GetAllProducts");
        }
    }
}
