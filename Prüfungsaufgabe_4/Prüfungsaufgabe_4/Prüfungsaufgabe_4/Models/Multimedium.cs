using System;
using System.Collections.Generic;

namespace Prüfungsaufgabe_4.Models;

public partial class Multimedium
{
    public int MultimediaId { get; set; }

    public string Titel { get; set; } = null!;

    public decimal Preis { get; set; }
}
