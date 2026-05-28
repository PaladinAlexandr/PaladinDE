using System;
using System.Collections.Generic;

namespace PaladinDE;

public partial class Order
{
    public int Id { get; set; }

    public DateTime? DateOrder { get; set; }

    public DateTime? DateDelivery { get; set; }

    public int? Address { get; set; }

    public int? Client { get; set; }

    public int? Code { get; set; }

    public int? Status { get; set; }

    public virtual Pickpoint? AddressNavigation { get; set; }

    public virtual User? ClientNavigation { get; set; }

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual StatusOrder? StatusNavigation { get; set; }
}
