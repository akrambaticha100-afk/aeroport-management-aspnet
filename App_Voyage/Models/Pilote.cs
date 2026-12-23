using System;
using System.Collections.Generic;

namespace App_Voyage.Models;

public partial class Pilote
{
    public int NumPil { get; set; }

    public string? NomPil { get; set; }

    public string? PrenomPil { get; set; }

    public string? VilleDomicile { get; set; }

    public string? NumTel { get; set; }

    public string? Email { get; set; }

    public decimal? Salaire { get; set; }

    public virtual ICollection<Vol> Vols { get; set; } = new List<Vol>();
}
