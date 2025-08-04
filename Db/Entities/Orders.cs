using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Orders
{
    public int OrderId { get; set; }

    public string? UserId { get; set; }

    public int Status { get; set; }

    public DateTime? OrderDate { get; set; }

    public virtual ICollection<Orderdetail> Orderdetail { get; set; } = new List<Orderdetail>();

    public virtual Aspnetusers? User { get; set; }
}
