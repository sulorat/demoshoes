using System;
using System.Collections.Generic;

namespace demoShoes.Models;

public partial class Tovar
{
    public int Id { get; set; }

    public string? Articul { get; set; }

    public string? Name { get; set; }

    public string? Unit { get; set; }

    public int? Price { get; set; }

    public string? Provider { get; set; }

    public string? Manufacturer { get; set; }

    public string? Category { get; set; }

    public int? Discount { get; set; }

    public int? Count { get; set; }

    public string? Description { get; set; }

    public string? Photopath { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
