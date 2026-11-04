using BellissimiVini.Models;

namespace BellissimiVini.ViewModels;

public class StockViewModel
{
    private readonly BouteilleModel modeleBouteille;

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

    public List<Bouteille> Bouteilles { get; private set; } = new List<Bouteille>();
    public string MessageStatut { get; private set; } = "";
    public string MotCle { get; set; } = "";
    public string ChampRecherche { get; set; } = "Tous les champs";

    public StockViewModel(BouteilleModel modeleBouteille)
    {
        this.modeleBouteille = modeleBouteille;
    }

    public void ChargerBouteilles()
    {
        try
        {
            Bouteilles = modeleBouteille.ChargerToutes();
            MessageStatut = Bouteilles.Count + " bouteille(s) dans le stock.";
        }
        catch (Exception erreur)
        {
            Bouteilles = new List<Bouteille>();
            MessageStatut = "Impossible de charger le stock : " + erreur.Message;
        }
    }

    public void RechercherBouteilles()
    {
        if (string.IsNullOrWhiteSpace(MotCle))
        {
            ChargerBouteilles();
            return;
        }

        try
        {
            Bouteilles = modeleBouteille.Rechercher(MotCle, ChampRecherche);
            MessageStatut = Bouteilles.Count + " résultat(s).";
        }
        catch (Exception erreur)
        {
            Bouteilles = new List<Bouteille>();
            MessageStatut = "Impossible de rechercher les bouteilles : " + erreur.Message;
        }
    }

    public void EffacerRecherche()
    {
        MotCle = "";
        ChampRecherche = ChampsRecherche[0];
        ChargerBouteilles();
    }
}
