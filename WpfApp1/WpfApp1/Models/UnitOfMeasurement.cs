using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class UnitOfMeasurement
{
    public int Id { get; set; }

    public string UnitOfMeasure { get; set; } = null!;

    public virtual ICollection<Item> Items { get; set; } = new List<Item>();
}
