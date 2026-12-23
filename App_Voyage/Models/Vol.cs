using System;
using System.Collections.Generic;

namespace App_Voyage.Models;

public partial class Vol
{
    public int NumVol { get; set; }

    public int? NumPil { get; set; }

    public int? NumAv { get; set; }

    public string? VilleDepart { get; set; }

    public string? VilleArrivee { get; set; }

    public DateTime? DateDepart { get; set; }

    public DateTime? DateArrivee { get; set; }

    public virtual Avion? NumAvNavigation { get; set; }

    public virtual Pilote? NumPilNavigation { get; set; }
}
