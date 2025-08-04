using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Aspnetuserlogins
{
    public string LoginProvider { get; set; } = null!;

    public string ProviderKey { get; set; } = null!;

    public string? ProviderDisplayName { get; set; }

    public string UserId { get; set; } = null!;

    public virtual Aspnetusers User { get; set; } = null!;
}
