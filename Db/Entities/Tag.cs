using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Tag
{
    public int TagId { get; set; }

    public string? TagName { get; set; }

    public virtual ICollection<Producttag> Producttag { get; set; } = new List<Producttag>();
}
