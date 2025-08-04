using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Aspnetusers
{
    public string Id { get; set; } = null!;

    public int GroupId { get; set; }

    public string? UserName { get; set; }

    public string? NormalizedUserName { get; set; }

    public string? Email { get; set; }

    public string? NormalizedEmail { get; set; }

    public bool EmailConfirmed { get; set; }

    public string? PasswordHash { get; set; }

    public string? SecurityStamp { get; set; }

    public string? ConcurrencyStamp { get; set; }

    public string? PhoneNumber { get; set; }

    public bool PhoneNumberConfirmed { get; set; }

    public bool TwoFactorEnabled { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public bool LockoutEnabled { get; set; }

    public int AccessFailedCount { get; set; }

    public virtual ICollection<Aspnetuserclaims> Aspnetuserclaims { get; set; } = new List<Aspnetuserclaims>();

    public virtual ICollection<Aspnetuserlogins> Aspnetuserlogins { get; set; } = new List<Aspnetuserlogins>();

    public virtual ICollection<Aspnetusertokens> Aspnetusertokens { get; set; } = new List<Aspnetusertokens>();

    public virtual ICollection<Orders> Orders { get; set; } = new List<Orders>();

    public virtual ICollection<Userprofile> Userprofile { get; set; } = new List<Userprofile>();

    public virtual ICollection<Aspnetroles> Role { get; set; } = new List<Aspnetroles>();
}
