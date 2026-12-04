using System;
using System.Collections.Generic;

namespace AutoSzerviz.Models;

public partial class Munkalapok
{
    public int Id { get; set; }

    public int AutoId { get; set; }

    public string Leiras { get; set; } = null!;

    public DateOnly Datum { get; set; }

    public decimal Ar { get; set; }

    public bool Elkeszult { get; set; }

    public virtual Autok Auto { get; set; } = null!;
}
