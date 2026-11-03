using BellissimiVini.Models;
using System.ComponentModel;

namespace BellissimiVini.ViewModels;

public class StockViewModel : INotifyPropertyChanged
{
    private readonly BouteilleModel modeleBouteille;
    private List<Bouteille> bouteilles = new List<Bouteille>();
    private string messageStatut = "";
    private string motCle = "";
    private string champRecherche = "Tous les champs";

    public event PropertyChangedEventHandler? PropertyChanged;

    public StockViewModel(BouteilleModel modeleBouteille)
    {
        this.modeleBouteille = modeleBouteille;
    }

    public List<string> ChampsRecherche { get; } = new List<string>
    {
        "Tous les champs",
        "Identifiant",
        "Code-barres",
        "Nom",
        "Description",
        "Prix",
        "Région",
        "Types"
    };

    public List<Bouteille> Bouteilles
    {
        get { return bouteilles; }
        private set
        {
            bouteilles = value;
            SignalerChangement("Bouteilles");
        }
    }

    public string MessageStatut
    {
        get { return messageStatut; }
        private set
        {
            messageStatut = value;
            SignalerChangement("MessageStatut");
        }
    }

    public string MotCle
    {
        get { return motCle; }
        set { motCle = value; }
    }

    public string ChampRecherche
    {
        get { return champRecherche; }
        set { champRecherche = value; }
    }

    public void ChargerBouteilles()
    {
        ChargerResultats(false);
    }

    public void RechercherBouteilles()
    {
        ChargerResultats(true);
    }

    public void EffacerRecherche()
    {
        MotCle = "";
        ChampRecherche = ChampsRecherche[0];
        ChargerBouteilles();
    }

    private void ChargerResultats(bool lancerRecherche)
    {
        try
        {
            if (lancerRecherche && !string.IsNullOrWhiteSpace(MotCle))
            {
                Bouteilles = modeleBouteille.Rechercher(MotCle, ChampRecherche);
                MessageStatut = Bouteilles.Count + " résultat(s).";
            }
            else
            {
                Bouteilles = modeleBouteille.ChargerToutes();
                MessageStatut = Bouteilles.Count + " bouteille(s) dans le stock.";
            }
        }
        catch (Exception erreur)
        {
            Bouteilles = new List<Bouteille>();
            MessageStatut = "Impossible de charger le stock : " + erreur.Message;
        }
    }

    private void SignalerChangement(string nomPropriete)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));
    }
}
