using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Aspnetroles
{
    public string Id { get; set; } = null!;

    public string? Name { get; set; }

    public string? NormalizedName { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public virtual ICollection<Aspnetroleclaims> Aspnetroleclaims { get; set; } = new List<Aspnetroleclaims>();

    public virtual ICollection<Aspnetusers> User { get; set; } = new List<Aspnetusers>();
}
