
namespace project.Models
{
    public class Product
    {
        public int Id { get; set; }

        // اطلاعات پایه
        public string Name { get; set; }
        public string SKU { get; set; }
        public string Brand { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public string ShortDescription { get; set; }
        public string Description { get; set; }

        // قیمت گذاری
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public decimal? CostPrice { get; set; }
        public string Tax { get; set; }

        // موجودی
        public int Stock { get; set; }
        public int LowStock { get; set; }
        public bool Backorder { get; set; }

        // ارسال و ابعاد
        public int? Weight { get; set; }
        public string ShippingClass { get; set; }
        public decimal? Length { get; set; }
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public string Warranty { get; set; }

        // انتشار
        public string Status { get; set; }
        public bool Featured { get; set; }
        public bool IsActive { get; set; }

        // تصویر
        public string ImageName { get; set; }

        // سئو
        public string SeoTitle { get; set; }
        public string Keywords { get; set; }
        public string SeoDescription { get; set; }
    }
}
