
using System.Collections.Generic;

namespace project.Models
{
    public class CustomerDashboardViewModel
    {
        public ApplicationUser User { get; set; }

        public List<Order> Orders { get; set; }
            = new List<Order>();
    }
}
