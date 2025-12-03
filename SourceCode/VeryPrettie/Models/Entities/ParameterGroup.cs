using System;
using System.Collections.Generic;

namespace VeryPrettie.Models.Entities;

public partial class ParameterGroup
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public bool IsVisible { get; set; }

    public virtual ICollection<Parameter> Parameters { get; set; } = new List<Parameter>();
}
