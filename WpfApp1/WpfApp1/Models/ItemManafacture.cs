using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class ItemManafacture
{
    public int Id { get; set; }

    public string Manafacturer { get; set; } = null!;

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}
