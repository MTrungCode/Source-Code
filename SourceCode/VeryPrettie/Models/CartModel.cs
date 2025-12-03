using VeryPrettie.Models.Entities;

namespace VeryPrettie.Models
{
    public class CartModel
    {
        public decimal ProductId { get; set; }
        public int Quantity { get; set; }

        // No require
        public string? Slug { get; set; }
        public string? ProductName { get; set; }
        public double Price { get; set; }
        public double NewPrice { get; set; }
        public List<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

        public bool IsAvailable { get; set; }
    }
}
