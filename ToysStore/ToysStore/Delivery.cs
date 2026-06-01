using System;
using System.Collections.Generic;

namespace ToysStore;

public partial class Delivery
{
    public int Id { get; set; }

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public string House { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public string FullAddress
    {
        get
        {
            return $"{Address} {City} {Street} {House}";
        }
    }
}
