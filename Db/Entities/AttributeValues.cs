using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class AttributeValues
{
    public int Id { get; set; }

    public int AttributeId { get; set; }

    public string? AttributeLabel { get; set; }

    public string? AttributeValue { get; set; }

    public virtual Attribute Attribute { get; set; } = null!;
}
