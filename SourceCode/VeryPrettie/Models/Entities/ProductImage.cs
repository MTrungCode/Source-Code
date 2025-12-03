using System;
using System.Collections.Generic;

namespace VeryPrettie.Models.Entities;

public partial class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string Url { get; set; } = null!;

    public int Sorting { get; set; }

    public virtual Product Product { get; set; } = null!;
}
