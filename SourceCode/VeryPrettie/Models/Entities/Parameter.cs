using System;
using System.Collections.Generic;

namespace VeryPrettie.Models.Entities;

public partial class Parameter
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Content { get; set; }

    public int ParamGroupId { get; set; }

    public int Sorting { get; set; }

    public bool IsVisible { get; set; }

    public virtual ParameterGroup ParamGroup { get; set; } = null!;
}
