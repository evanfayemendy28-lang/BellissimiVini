using System;
using System.Collections.Generic;
using System.Text;

namespace BellissimiVini.model
{
    public sealed class BouteilleStock
    {
        public int IdBouteilleReference { get; set; }
        public int IdEmplacement { get; set; }
        public string Zone { get; set; } = string.Empty;
        public int Rangee { get; set; }
        public int Colonne { get; set; }
        public int CapaciteMax { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Types { get; set; } = string.Empty;
        public int Quantite { get; set; }
    }
}
