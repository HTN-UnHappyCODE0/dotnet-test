using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Aspnetuserclaims
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public string? ClaimType { get; set; }

    public string? ClaimValue { get; set; }

    public virtual Aspnetusers User { get; set; } = null!;
}
