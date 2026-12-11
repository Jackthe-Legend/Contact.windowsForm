using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.Data;
using project.Models;

namespace project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _users;
        private readonly RoleManager<IdentityRole> _roles;
        public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users, RoleManager<IdentityRole> roles)
        { _db = db; _users = users; _roles = roles; }

        public IActionResult Index()
        {
            var model = new AdminDashboardViewModel
            {
                UserCount = _users.Users.Count(),
                ProductCount = _db.Products.Count(),
                LowStockCount = _db.Products.Count(p => p.Stock <= p.LowStock),
                PendingOrderCount = _db.Orders.Count(o => o.Status == "Pending"),
                TotalRevenue = _db.Orders.Where(o => o.Status == "Delivered").Sum(o => (decimal?)o.TotalPrice) ?? 0m,
                RecentOrders = _db.Orders.OrderByDescending(o => o.CreatedAt).Take(8).ToList(),
                LowStockProducts = _db.Products.Where(p => p.Stock <= p.LowStock).OrderBy(p => p.Stock).Take(6).ToList()
            };
            return View(model);
        }

        public async Task<IActionResult> Users()
        {
            var model = new List<AdminUserListItemViewModel>();
            foreach (var user in await _users.Users.ToListAsync())
            {
                model.Add(new AdminUserListItemViewModel
                {
                    User = user,
                    Roles = await _users.GetRolesAsync(user)
                });
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult CreateUser() { return View(new AdminCreateUserViewModel { Role = "Customer" }); }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(AdminCreateUserViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.PhoneNumber)) ModelState.AddModelError("PhoneNumber", "شماره موبایل الزامی است.");
            if (string.IsNullOrWhiteSpace(model.Password) || model.Password.Length < 6) ModelState.AddModelError("Password", "رمز عبور باید حداقل ۶ کاراکتر باشد.");
            if (!ModelState.IsValid) return View(model);
            if (await _users.FindByNameAsync(model.PhoneNumber.Trim()) != null) { ModelState.AddModelError("PhoneNumber", "این شماره قبلاً ثبت شده است."); return View(model); }
            var user = new ApplicationUser { UserName = model.PhoneNumber.Trim(), PhoneNumber = model.PhoneNumber.Trim(), FullName = model.FullName };
            var result = await _users.CreateAsync(user, model.Password);
            if (!result.Succeeded) { foreach (var e in result.Errors) ModelState.AddModelError("", e.Description); return View(model); }
            var role = model.Role == "Admin" ? "Admin" : "Customer";
            if (!await _roles.RoleExistsAsync(role)) await _roles.CreateAsync(new IdentityRole(role));
            await _users.AddToRoleAsync(user, role);
            TempData["AdminMessage"] = "حساب کاربری ایجاد شد.";
            return RedirectToAction("Users");
        }

        public async Task<IActionResult> Roles()
        {
            var model = new List<AdminUserListItemViewModel>();
            foreach (var user in await _users.Users.ToListAsync())
            {
                model.Add(new AdminUserListItemViewModel
                {
                    User = user,
                    Roles = await _users.GetRolesAsync(user)
                });
            }
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SetRole(string userId, string role)
        {
            var user = await _users.FindByIdAsync(userId); if (user == null) return NotFound();
            if (role != "Admin")
            {
                var adminUsers = await _users.GetUsersInRoleAsync("Admin");
                if (adminUsers.Count <= 1 && adminUsers.Any(u => u.Id == user.Id))
                {
                    TempData["AdminMessage"] = "حداقل یک مدیر باید در سیستم باقی بماند.";
                    return RedirectToAction("Roles");
                }
            }
            var current = await _users.GetRolesAsync(user);
            if (current.Contains("Admin")) await _users.RemoveFromRoleAsync(user, "Admin");
            if (current.Contains("Customer")) await _users.RemoveFromRoleAsync(user, "Customer");
            var target = role == "Admin" ? "Admin" : "Customer";
            if (!await _roles.RoleExistsAsync(target)) await _roles.CreateAsync(new IdentityRole(target));
            await _users.AddToRoleAsync(user, target);
            TempData["AdminMessage"] = "نقش کاربر به‌روزرسانی شد.";
            return RedirectToAction("Roles");
        }

        public IActionResult Categories()
        {
            var model = _db.Products
                .Where(p => p.Category != null && p.Category != "")
                .GroupBy(p => p.Category)
                .Select(g => new AdminCategoryItemViewModel { Name = g.Key, Count = g.Count() })
                .OrderBy(x => x.Name)
                .ToList();
            return View(model);
        }
        public IActionResult OrderReports()
        {
            var model = new AdminOrderReportsViewModel
            {
                Total = _db.Orders.Count(),
                Pending = _db.Orders.Count(o => o.Status == "Pending"),
                Delivered = _db.Orders.Count(o => o.Status == "Delivered"),
                Cancelled = _db.Orders.Count(o => o.Status == "Cancelled"),
                Orders = _db.Orders.OrderByDescending(o => o.CreatedAt).Take(30).ToList()
            };
            return View(model);
        }
        public IActionResult Analytics()
        {
            var soldItems = _db.OrderItems.Include(i => i.Product).ToList();
            var model = new AdminAnalyticsViewModel
            {
                UserCount = _users.Users.Count(),
                ProductCount = _db.Products.Count(),
                OrderCount = _db.Orders.Count(),
                Revenue = _db.Orders.Where(o => o.Status == "Delivered").Sum(o => (decimal?)o.TotalPrice) ?? 0m,
                TopProducts = soldItems.Where(i => i.Product != null)
                    .GroupBy(i => new { i.ProductId, i.Product.Name })
                    .Select(g => new AdminTopProductViewModel { Name = g.Key.Name, Quantity = g.Sum(x => x.Quantity) })
                    .OrderByDescending(x => x.Quantity).Take(10).ToList()
            };
            return View(model);
        }
        public IActionResult Revenue()
        {
            var deliveredOrders = _db.Orders.Where(o => o.Status == "Delivered").OrderByDescending(o => o.CreatedAt).ToList();
            return View(new AdminRevenueViewModel
            {
                Revenue = deliveredOrders.Sum(o => o.TotalPrice),
                Orders = deliveredOrders
            });
        }

        public IActionResult Transactions()
        {
            var model = _db.Orders.OrderByDescending(o => o.CreatedAt).Take(100).ToList();
            return View(model);
        }
        public IActionResult Invoices()
        { var orders = _db.Orders.OrderByDescending(o => o.CreatedAt).ToList(); return View(orders); }
        public IActionResult Settings() { return View(); }
        public IActionResult Configuration()
        {
            return View(new AdminConfigurationViewModel
            {
                Environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"
            });
        }
        public IActionResult Backup() { return View(); }
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DownloadBackup()
        {
            var products = _db.Products.AsNoTracking().Select(p => new { p.Id, p.Name, p.SKU, p.Brand, p.Category, p.Price, p.Stock, p.Status, p.IsActive }).ToList();
            var orders = _db.Orders.Include(o => o.OrderItems).AsNoTracking().ToList().Select(o => new { o.Id, o.UserId, o.FullName, o.PhoneNumber, o.Address, o.City, o.PostalCode, o.TotalPrice, o.Status, o.CreatedAt,
                Items = o.OrderItems.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice, i.TotalPrice }).ToList() }).ToList();
            var data = new { CreatedAt = DateTime.UtcNow, Products = products, Orders = orders };
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            return File(Encoding.UTF8.GetBytes(json), "application/json; charset=utf-8", "nava-backup-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".json");
        }
    }
}
