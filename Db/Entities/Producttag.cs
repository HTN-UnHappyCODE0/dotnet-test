using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Producttag
{
    public int ProductTagId { get; set; }

    public int? TagId { get; set; }

    public int? ProductId { get; set; }

    public virtual Product? Product { get; set; }

    public virtual Tag? Tag { get; set; }
}
