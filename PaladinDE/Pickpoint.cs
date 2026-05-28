using System;
using System.Collections.Generic;

namespace PaladinDE;

public partial class Pickpoint
{
    public int Id { get; set; }

    public int? IndexHouse { get; set; }

    public string? City { get; set; }

    public string? Street { get; set; }

    public double? House { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
