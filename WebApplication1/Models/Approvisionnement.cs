

using System;

namespace Models
{
    public class Approvisionnement
    {
        public string Reference { get; set; }
        public DateTime DateAppro { get; set; }
        public string Fournisseur { get; set; }
        public string Article { get; set; }
        public int Quantite { get; set; }
        public double PrixUnitaire { get; set; }

        public double MontantTotal => Quantite * PrixUnitaire;
        public string Statut { get; set; } = "En attente";
    }
}
