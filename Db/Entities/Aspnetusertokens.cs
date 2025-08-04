using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Aspnetusertokens
{
    public string UserId { get; set; } = null!;

    public string LoginProvider { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Value { get; set; }

    public virtual Aspnetusers User { get; set; } = null!;
}
