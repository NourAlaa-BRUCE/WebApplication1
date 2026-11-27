using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 30000,
                Category = "Electronics"
            },
            new Product
            {
                Id = 2,
                Name = "Mouse",
                Price = 500,
                Category = "Accessories"
            },
            new Product
            {
                Id = 3,
                Name = "Keyboard",
                Price = 1000,
                Category = "Accessories"
            }
        };

        public IActionResult Index()
        {
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
                return View(product);

            product.Id = products.Max(p => p.Id) + 1;

            products.Add(product);

            return RedirectToAction("Index");
        }

        [HttpGet("/products/search")]
        public IActionResult Search([FromQuery] string category)
        {
            var result = products
                .Where(p => p.Category.Contains(
                    category ?? "",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            return View("Index", result);
        }
    }
}
