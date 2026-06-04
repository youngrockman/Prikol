using System;
using System.Collections.Generic;

namespace DemkaVeliki.Models;

public partial class Deliverypoint
{
    public int PointId { get; set; }

    public string? PointName { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
