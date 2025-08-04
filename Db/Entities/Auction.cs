using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Auction
{
    public int AuctionId { get; set; }

    public int ProductId { get; set; }

    public uint StartPrice { get; set; }

    public int PriceStep { get; set; }

    public string? UserIdWin { get; set; }

    public uint? SoldPrice { get; set; }

    public DateTime StartTime { get; set; }

    public int Duration { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}
