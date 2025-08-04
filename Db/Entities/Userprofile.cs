using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Userprofile
{
    public int ProfileId { get; set; }

    public string? UserId { get; set; }

    public string? Fullname { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? AvatarUrl { get; set; }

    public virtual Aspnetusers? User { get; set; }
}
