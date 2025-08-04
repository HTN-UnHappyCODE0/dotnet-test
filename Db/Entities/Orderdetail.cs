using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Orderdetail
{
    public int OrderDetailId { get; set; }

    public int? ProductId { get; set; }

    public int? OrderId { get; set; }

    public virtual Orders? Order { get; set; }

    public virtual Product? Product { get; set; }
}
