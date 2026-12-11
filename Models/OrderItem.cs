
namespace project.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        // ارتباط با سفارش
        public int OrderId { get; set; }
        public Order Order { get; set; }

        // ارتباط با محصول
        public int ProductId { get; set; }
        public Product Product { get; set; }

        // اطلاعات خرید
        public int Quantity { get; set; }

        // قیمت محصول در زمان ثبت سفارش
        public decimal UnitPrice { get; set; }

        // مجموع قیمت این محصول
        public decimal TotalPrice { get; set; }
    }
}
