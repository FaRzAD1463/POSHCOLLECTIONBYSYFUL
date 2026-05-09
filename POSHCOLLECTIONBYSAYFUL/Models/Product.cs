namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public string? Image2Url { get; set; }

        public string? Image3Url { get; set; }

        public string? Image4Url { get; set; }
        public string Color { get; set; } = string.Empty;
        public string Sizes { get; set; } = string.Empty;
        public bool IsNew { get; set; }
        public bool IsFeatured { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }

        public string? SubCategory { get; set; }
        public Category Category { get; set; } = null!;
    }
}