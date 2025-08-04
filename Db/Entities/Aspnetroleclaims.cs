using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Aspnetroleclaims
{
    public int Id { get; set; }

    public string RoleId { get; set; } = null!;

    public string? ClaimType { get; set; }

    public string? ClaimValue { get; set; }

    public virtual Aspnetroles Role { get; set; } = null!;
}
