using System;
using System.Collections.Generic;

namespace VeryPrettie.Models.Entities;

public partial class ProductCategory
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Slug { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public int Sorting { get; set; }

    public bool IsVisible { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
