using System;
using System.Collections.Generic;

namespace ToysStore;

public partial class Order
{
    public int Id { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public int DeliveryId { get; set; }

    public int UserId { get; set; }

    public int Code { get; set; }

    public int StatusId { get; set; }

    public virtual Delivery Delivery { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual Status Status { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public string Articles
    {
        get
        {
            var articles = OrderProducts.Select(po => po.Product.Article).ToList();

            return string.Join(" ", articles);
        }
    }
}
