using BellissimiVini.model;
using System.Collections.ObjectModel;

namespace BellissimiVini.viewmodel
{
    public class StatistiqueViewModel
    {
        private readonly StatistiqueModel modelStatistique;

        public int NbBouteilles { get; private set; }
        public decimal ValeurTotale { get; private set; }
        public List<StatistiqueLigne> BouteillesParRegion { get; private set; } = new List<StatistiqueLigne>();
        public List<StatistiqueLigne> BouteillesParType { get; private set; } = new List<StatistiqueLigne>();
        public string MessageStatut { get; private set; } = "";

        public StatistiqueViewModel(StatistiqueModel statistiqueModel)
        {
            this.modelStatistique = statistiqueModel;
        }

        public void ChargerStatistique()
        {
            try
            {
                NbBouteilles = modelStatistique.GetNombreBouteilles();
                ValeurTotale = modelStatistique.GetValeurTotale();
                BouteillesParRegion = modelStatistique.GetBouteillesParRegion();
                BouteillesParType = modelStatistique.GetBouteillesParType();
                MessageStatut = "";
            }
            catch (Exception erreur)
            {
                NbBouteilles = 0;
                ValeurTotale = 0;
                BouteillesParRegion = new List<StatistiqueLigne>();
                BouteillesParType = new List<StatistiqueLigne>();
                MessageStatut = "Impossible de charger les statistiques : " + erreur.Message;
            }
        }
    }
}