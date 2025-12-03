using System;
using System.Collections.Generic;

namespace VeryPrettie.Models.Entities;

public partial class Menu
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? ParentId { get; set; }

    public string? Status { get; set; }

    public string? Url { get; set; }

    public string? Icon { get; set; }

    public int Sorting { get; set; }

    public bool IsVisible { get; set; }

    public bool CanDelete { get; set; }
}
