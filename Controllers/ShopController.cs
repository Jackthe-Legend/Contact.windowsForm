
using Microsoft.AspNetCore.Mvc;
using project.Data;
using System.Linq;

namespace project.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShopController(ApplicationDbContext context)
        {
            _context = context;
        }

        // صفحه اصلی فروشگاه و فهرست محصولات
        public IActionResult Index()
        {
            var products = _context.Products
                .Where(p => p.IsActive && p.Status == "active")
                .ToList();

            return View(products);
        }

        // جزئیات یک محصول
        public IActionResult Details(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p =>
                    p.Id == id &&
                    p.IsActive &&
                    p.Status == "active");

            if (product == null)
                return NotFound();

            return View("~/Views/Shop/Details.cshtml", product);
        }
    }
}
