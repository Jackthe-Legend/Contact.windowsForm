
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using project.Data;
using project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace project.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        private const string CartSessionKey = "ShoppingCart";

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PlaceOrder(
            string fullName,
            string phoneNumber,
            string address,
            string city,
            string postalCode)
        {
            var cart = GetCart();

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(phoneNumber) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(postalCode))
            {
                TempData["CheckoutMessage"] = "لطفاً تمام اطلاعات را تکمیل کنید.";
                return RedirectToAction("Index");
            }

            var order = new Order
            {
                UserId = User.FindFirst(
    System.Security.Claims.ClaimTypes.NameIdentifier).Value,
                FullName = fullName.Trim(),
                PhoneNumber = phoneNumber.Trim(),
                Address = address.Trim(),
                City = city.Trim(),
                PostalCode = postalCode.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            decimal totalPrice = 0;

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    foreach (var item in cart)
                    {
                        var product = _context.Products.FirstOrDefault(p =>
                            p.Id == item.ProductId &&
                            p.IsActive &&
                            p.Status == "active");

                        if (product == null || item.Quantity <= 0 ||
                            product.Stock < item.Quantity)
                        {
                            transaction.Rollback();

                            TempData["CheckoutMessage"] =
                                "یکی از محصولات ناموجود شده یا موجودی کافی ندارد.";

                            return RedirectToAction("Index");
                        }

                        decimal itemTotal = product.Price * item.Quantity;

                        order.OrderItems.Add(new OrderItem
                        {
                            ProductId = product.Id,
                            Quantity = item.Quantity,
                            UnitPrice = product.Price,
                            TotalPrice = itemTotal
                        });

                        totalPrice += itemTotal;

                        product.Stock -= item.Quantity;
                    }

                    order.TotalPrice = totalPrice;

                    _context.Orders.Add(order);
                    _context.SaveChanges();

                    transaction.Commit();

                    HttpContext.Session.Remove(CartSessionKey);

                    return RedirectToAction("Success", new { id = order.Id });
                }
                catch
                {
                    transaction.Rollback();

                    TempData["CheckoutMessage"] =
                        "ثبت سفارش با خطا مواجه شد. دوباره تلاش کنید.";

                    return RedirectToAction("Index");
                }
            }
        }

        [HttpGet]
        public IActionResult Success(int id)
        {
            var order = _context.Orders.FirstOrDefault(o =>
                o.Id == id && o.UserId == User.FindFirst(
                    System.Security.Claims.ClaimTypes.NameIdentifier).Value);

            if (order == null)
                return NotFound();

            return View(order);
        }

        private List<CartItem> GetCart()
        {
            var json = HttpContext.Session.GetString(CartSessionKey);

            if (string.IsNullOrEmpty(json))
                return new List<CartItem>();

            return JsonSerializer.Deserialize<List<CartItem>>(json)
                   ?? new List<CartItem>();
        }
    }
}
