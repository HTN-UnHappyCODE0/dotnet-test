using System;
using System.Collections.Generic;

namespace test_01.Db.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public int? CategoryId { get; set; }

    public int? AuthorId { get; set; }

    public string? ProductName { get; set; }

    public decimal? Price { get; set; }

    public string? Description { get; set; }

    public int Popularity { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public int ProjectId { get; set; }

    public int? Quantity { get; set; }

    public virtual ICollection<Auction> Auction { get; set; } = new List<Auction>();

    public virtual Author? Author { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Orderdetail> Orderdetail { get; set; } = new List<Orderdetail>();

    public virtual ICollection<Productimage> Productimage { get; set; } = new List<Productimage>();

    public virtual ICollection<Producttag> Producttag { get; set; } = new List<Producttag>();

    public virtual Project Project { get; set; } = null!;
}
