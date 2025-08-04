using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Project
{
    public int ProjectId { get; set; }

    public string? ProjectName { get; set; }

    public string? Description { get; set; }

    public decimal? MoneyNeed { get; set; }

    public decimal? MoneyHave { get; set; }

    public virtual ICollection<Product> Product { get; set; } = new List<Product>();
}
