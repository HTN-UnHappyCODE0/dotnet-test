using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class ProductAttribute
{
    public int ProductId { get; set; }

    public int AttributeId { get; set; }

    public int? AttributeValueId { get; set; }

    public virtual Attribute Attribute { get; set; } = null!;

    public virtual Product Product { get; set; } = null!;
}
