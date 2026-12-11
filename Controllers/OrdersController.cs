using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.Data;
using System.Linq;

namespace project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        // لیست تمام سفارش‌ها
        public IActionResult Index(string status)
        {
            var query = _context.Orders.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(o => o.Status == status);

            var orders = query.OrderByDescending(o => o.CreatedAt).ToList();
            ViewBag.FilterStatus = status;
            return View(orders);
        }

        // نمایش جزئیات سفارش
        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
                return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateStatus(int id, string status)
        {
            string[] allowedStatuses =
            {
        "Pending",
        "Processing",
        "Shipped",
        "Delivered"
    };

            if (string.IsNullOrWhiteSpace(status) || !allowedStatuses.Contains(status))
                return BadRequest("وضعیت انتخاب‌شده معتبر نیست.");

            var order = _context.Orders.Find(id);

            if (order == null)
                return NotFound();

            order.Status = status;

            _context.SaveChanges();

            TempData["OrderMessage"] = "وضعیت سفارش با موفقیت تغییر کرد.";

            return RedirectToAction("Details", new { id = id });
        }
    }
}
