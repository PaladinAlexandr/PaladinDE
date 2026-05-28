using System;
using System.Collections.Generic;

namespace PaladinDE;

public partial class Product
{
    public string? Article { get; set; }

    public string? NameProduct { get; set; }

    public string? UnitMetric { get; set; }

    public decimal? Price { get; set; }

    public int? Supplier { get; set; }

    public int? Manufacture { get; set; }

    public int? Category { get; set; }

    public decimal? Discount { get; set; }

    public int? Amount { get; set; }

    public string? Descrtiption { get; set; }

    public string? Photo { get; set; }

    public int Id { get; set; }

    public virtual Category? CategoryNavigation { get; set; }

    public virtual Manufacture? ManufactureNavigation { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Supplier? SupplierNavigation { get; set; }
}
