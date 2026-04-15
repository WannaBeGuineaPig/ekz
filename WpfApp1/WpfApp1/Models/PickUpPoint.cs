using System;
using System.Collections.Generic;

namespace WpfApp1.Models;

public partial class PickUpPoint
{
    public int Id { get; set; }

    public decimal Index { get; set; }

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public decimal? NumberStreet { get; set; }
}
