using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Productimage
{
    public int ImageId { get; set; }

    public int? ProductId { get; set; }

    public string? ImageUrl { get; set; }

    public virtual Product? Product { get; set; }
}
