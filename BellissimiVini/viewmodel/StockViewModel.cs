using BellissimiVini.Models;
using System.ComponentModel;

namespace BellissimiVini.ViewModels;

/// <summary>Prépare les données du stock pour la fenêtre.</summary>
public class StockViewModel : INotifyPropertyChanged
{
    private readonly BouteilleModel modeleBouteille;
    private List<Bouteille> bouteilles = new List<Bouteille>();
    private string messageStatut = "";
    private bool chargementEnCours;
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

    public bool ChargementEnCours
    {
        get { return chargementEnCours; }
        private set
        {
            chargementEnCours = value;
            SignalerChangement("ChargementEnCours");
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

    public async Task ChargerBouteillesAsync()
    {
        await ChargerResultatsAsync(false);
    }

    public async Task RechercherBouteillesAsync()
    {
        await ChargerResultatsAsync(true);
    }

    public async Task EffacerRechercheAsync()
    {
        MotCle = "";
        ChampRecherche = ChampsRecherche[0];
        await ChargerBouteillesAsync();
    }

    private async Task ChargerResultatsAsync(bool lancerRecherche)
    {
        if (ChargementEnCours)
        {
            return;
        }

        ChargementEnCours = true;

        try
        {
            if (lancerRecherche && !string.IsNullOrWhiteSpace(MotCle))
            {
                Bouteilles = await modeleBouteille.RechercherAsync(MotCle, ChampRecherche);
                MessageStatut = Bouteilles.Count + " résultat(s).";
            }
            else
            {
                Bouteilles = await modeleBouteille.ChargerToutesAsync();
                MessageStatut = Bouteilles.Count + " bouteille(s) dans le stock.";
            }
        }
        catch (Exception erreur)
        {
            Bouteilles = new List<Bouteille>();
            MessageStatut = "Impossible de charger le stock : " + erreur.Message;
        }
        finally
        {
            ChargementEnCours = false;
        }
    }

    private void SignalerChangement(string nomPropriete)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));
    }
}
