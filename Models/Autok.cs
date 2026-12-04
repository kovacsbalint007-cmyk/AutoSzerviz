using System;
using System.Collections.Generic;

namespace AutoSzerviz.Models;

public partial class Autok
{
    public int Id { get; set; }

    public int UgyfelId { get; set; }

    public string Rendszam { get; set; } = null!;

    public string Marka { get; set; } = null!;

    public string Modell { get; set; } = null!;

    public string KepUrl { get; set; } = null!;

    public virtual ICollection<Munkalapok> Munkalapok { get; set; } = new List<Munkalapok>();

    public virtual Ugyfelek Ugyfel { get; set; } = null!;
}
