
namespace project.Models
{
    public class CartItem
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public decimal Price { get; set; }

        public string ImageName { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice
        {
            get { return Price * Quantity; }
        }
    }
}
