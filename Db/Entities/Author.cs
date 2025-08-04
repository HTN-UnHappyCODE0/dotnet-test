using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Author
{
    public int AuthorId { get; set; }

    public string? AuthorName { get; set; }

    public virtual ICollection<Product> Product { get; set; } = new List<Product>();
}
