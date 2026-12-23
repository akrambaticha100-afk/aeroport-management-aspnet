using System;
using System.Collections.Generic;

namespace App_Voyage.Models;

public partial class Avion
{
    public int NumAv { get; set; }

    public string? NomAv { get; set; }

    public int? Capacite { get; set; }

    public string? Localisation { get; set; }

    public virtual ICollection<Vol> Vols { get; set; } = new List<Vol>();
}
