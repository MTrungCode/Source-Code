using System;
using System.Collections.Generic;

namespace VeryPrettie.Models.Entities;

public partial class SlideCarousel
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Title { get; set; }

    public string? Content { get; set; }

    public string? FilePath { get; set; }

    public string? Url { get; set; }

    public int Sorting { get; set; }

    public string Status { get; set; } = null!;
}
