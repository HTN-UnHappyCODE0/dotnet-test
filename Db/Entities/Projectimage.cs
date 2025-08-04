using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Projectimage
{
    public int ImageId { get; set; }

    public int? ProjectId { get; set; }

    public string? ImageUrl { get; set; }
}
