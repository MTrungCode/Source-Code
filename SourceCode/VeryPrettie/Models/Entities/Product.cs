using System;
using System.Collections.Generic;

namespace VeryPrettie.Models.Entities;

public partial class Product
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string Code { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Introduce { get; set; }

    public string Content { get; set; } = null!;

    public int Quantity { get; set; }

    public double Price { get; set; }

    public double? Discount { get; set; }

    public DateTime? PromotionEnd { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int ViewCount { get; set; }

    public bool IsVisible { get; set; }

    public virtual ProductCategory Category { get; set; } = null!;

    public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
}
