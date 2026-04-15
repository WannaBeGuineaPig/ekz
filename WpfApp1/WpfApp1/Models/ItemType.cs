using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class ItemType
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}
