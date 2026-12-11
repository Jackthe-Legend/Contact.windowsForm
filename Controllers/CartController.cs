
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace project.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string CartSessionKey = "ShoppingCart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // نمایش سبد خرید
        public IActionResult Index()
        {
            var cart = GetCart();

            return View(cart);
        }

        // افزودن محصول به سبد خرید
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(int id, int quantity = 1)
        {
            var product = _context.Products.FirstOrDefault(p =>
                p.Id == id &&
                p.IsActive &&
                p.Status == "active");

            if (product == null)
                return NotFound();

            if (quantity < 1)
                quantity = 1;

            var cart = GetCart();

            var item = cart.FirstOrDefault(p => p.ProductId == id);

            int currentQuantity = item != null ? item.Quantity : 0;

            if (currentQuantity + quantity > product.Stock)
            {
                TempData["CartMessage"] = "موجودی محصول کافی نیست.";
                return RedirectToAction("Details", "Shop", new { id = id });
            }

            if (item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Price = product.Price,
                    ImageName = product.ImageName,
                    Quantity = quantity
                });
            }

            SaveCart(cart);

            TempData["CartMessage"] = "محصول با موفقیت به سبد خرید اضافه شد.";

            return RedirectToAction("Index");
        }

        // افزایش تعداد محصول
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Increase(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(p => p.ProductId == id);

            if (item == null)
                return NotFound();

            var product = _context.Products.FirstOrDefault(p =>
                p.Id == id &&
                p.IsActive &&
                p.Status == "active");

            if (product == null)
                return NotFound();

            if (item.Quantity < product.Stock)
                item.Quantity++;

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // کاهش تعداد محصول
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Decrease(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(p => p.ProductId == id);

            if (item == null)
                return NotFound();

            item.Quantity--;

            if (item.Quantity <= 0)
                cart.Remove(item);

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // حذف یک محصول
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(p => p.ProductId == id);

            if (item != null)
                cart.Remove(item);

            SaveCart(cart);

            return RedirectToAction("Index");
        }

        // خالی کردن سبد خرید
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(CartSessionKey);

            return RedirectToAction("Index");
        }

        // دریافت سبد خرید از Session
        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(json))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(json)
                   ?? new List<CartItem>();
        }

        // ذخیره سبد خرید در Session
        private void SaveCart(List<CartItem> cart)
        {
            var json = JsonSerializer.Serialize(cart);

            HttpContext.Session.SetString(CartSessionKey, json);
        }
    }
}
