using System.Collections.Generic;
namespace project.Models
{
    public class AdminDashboardViewModel
    {
        public int UserCount { get; set; }
        public int ProductCount { get; set; }
        public int LowStockCount { get; set; }
        public int PendingOrderCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Order> RecentOrders { get; set; } = new List<Order>();
        public List<Product> LowStockProducts { get; set; } = new List<Product>();
    }
    public class AdminCreateUserViewModel
    {
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
    }
}
