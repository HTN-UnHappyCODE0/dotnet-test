using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Category
{
    public int CategoryId { get; set; }

    public string? CategoryName { get; set; }

    public string? CategoryDescription { get; set; }

    public virtual ICollection<Product> Product { get; set; } = new List<Product>();
}
