using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Attribute
{
    public int AttributeId { get; set; }

    public string AttributeName { get; set; } = null!;

    public virtual ICollection<AttributeValues> AttributeValues { get; set; } = new List<AttributeValues>();
}
