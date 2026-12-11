using System.Collections.Generic;

namespace project.Models
{
    public class AdminUserListItemViewModel
    {
        public ApplicationUser User { get; set; }
        public IList<string> Roles { get; set; } = new List<string>();
    }

    public class AdminCategoryItemViewModel
    {
        public string Name { get; set; }
        public int Count { get; set; }
    }

    public class AdminOrderReportsViewModel
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int Delivered { get; set; }
        public int Cancelled { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
    }

    public class AdminTopProductViewModel
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
    }

    public class AdminAnalyticsViewModel
    {
        public int UserCount { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
        public List<AdminTopProductViewModel> TopProducts { get; set; } = new List<AdminTopProductViewModel>();
    }

    public class AdminRevenueViewModel
    {
        public decimal Revenue { get; set; }
        public List<Order> Orders { get; set; } = new List<Order>();
    }

    public class AdminConfigurationViewModel
    {
        public string Environment { get; set; }
    }
}
