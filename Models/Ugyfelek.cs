using System;
using System.Collections.Generic;

namespace AutoSzerviz.Models;

public partial class Ugyfelek
{
    public int Id { get; set; }

    public string Nev { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefonszam { get; set; } = null!;

    public virtual ICollection<Autok> Autok { get; set; } = new List<Autok>();
}
