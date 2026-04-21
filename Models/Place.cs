using System;
using System.Collections.Generic;

namespace demoShoes.Models;

public partial class Place
{
    public int Id { get; set; }

    public int Number { get; set; }

    public string? Coty { get; set; }

    public string? Street { get; set; }

    public int? House { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
