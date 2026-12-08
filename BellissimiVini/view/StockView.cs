using BellissimiVini.Models;
using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class StockView : Form
{
    private readonly StockViewModel modeleVue;

    public StockView(StockViewModel viewModel)
    {
        InitializeComponent();
        DoubleBuffered = true;
        BackColor = Color.FromArgb(64, 20, 32);
        BackgroundImageLayout = ImageLayout.Stretch;
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        modeleVue = viewModel;

        btn_close.Click += BoutonQuitter_Click;
        btn_back.Click += BoutonRetour_Click;
        comboBox_Trie.Items.AddRange(new object[]
        {
            "Identifiant", "Code-barres", "Date d'entrée", "Nom",
            "Description", "Prix", "Région", "Types"
        });
        comboBox_Trie.SelectedIndex = -1;
    }

    private void stock_Load(object sender, EventArgs e)
    {
        comboBox_Type.DataSource = modeleVue.ChampsRecherche;
        comboBox_Type.SelectedIndex = 0;
        modeleVue.ChargerBouteilles();
        AfficherBouteilles();
    }

    private void bouton_recherche_Click(object sender, EventArgs e)
    {
        modeleVue.MotCle = textBox_recherche.Text;

        if (comboBox_Type.SelectedItem is string champRecherche)
        {
            modeleVue.ChampRecherche = champRecherche;
        }
        else
        {
            modeleVue.ChampRecherche = "Tous les champs";
        }

        modeleVue.RechercherBouteilles();
        AfficherBouteilles();
    }

    private void bouton_effacer_Click(object sender, EventArgs e)
    {
        textBox_recherche.Clear();
        comboBox_Type.SelectedIndex = 0;
        comboBox_Trie.SelectedIndex = -1;
        modeleVue.EffacerRecherche();
        AfficherBouteilles();
    }

    private void BoutonQuitter_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }

    private void BoutonRetour_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void comboBox_Trie_SelectedIndexChanged(object sender, EventArgs e)
    {
        AfficherBouteilles();
    }

    private void comboBox_ordre_SelectedIndexChanged(object sender, EventArgs e)
    {
        AfficherBouteilles();
    }

    private void AfficherBouteilles()
    {
        List<Bouteille> bouteillesAffichees = new List<Bouteille>(modeleVue.Bouteilles);

        if (comboBox_Trie.SelectedItem != null)
        {
            bouteillesAffichees.Sort(ComparerBouteilles);
        }

        tableauBouteilles.DataSource = null;
        tableauBouteilles.DataSource = bouteillesAffichees;
        messageStatut.Text = modeleVue.MessageStatut;
    }

    private int ComparerBouteilles(Bouteille premiereBouteille, Bouteille deuxiemeBouteille)
    {
        int resultat = 0;
        string champTrie = "";

        if (comboBox_Trie.SelectedItem is string champSelectionne)
        {
            champTrie = champSelectionne;
        }

        switch (champTrie)
        {
            case "Identifiant":
                resultat = premiereBouteille.Id_Bouteille.CompareTo(deuxiemeBouteille.Id_Bouteille);
                break;
            case "Code-barres":
                resultat = string.Compare(premiereBouteille.CodeBarre, deuxiemeBouteille.CodeBarre, true);
                break;
            case "Date d'entrée":
                DateTime premiereDate = DateTime.MinValue;
                DateTime deuxiemeDate = DateTime.MinValue;

                if (premiereBouteille.DateEntree != null)
                {
                    premiereDate = premiereBouteille.DateEntree.Value;
                }

                if (deuxiemeBouteille.DateEntree != null)
                {
                    deuxiemeDate = deuxiemeBouteille.DateEntree.Value;
                }

                resultat = premiereDate.CompareTo(deuxiemeDate);
                break;
            case "Nom":
                resultat = string.Compare(
                    premiereBouteille.Nom,
                    deuxiemeBouteille.Nom,
                    true);
                break;
            case "Description":
                resultat = string.Compare(
                    premiereBouteille.Description,
                    deuxiemeBouteille.Description,
                    true);
                break;
            case "Prix":
                decimal premierPrix = 0;
                decimal deuxiemePrix = 0;

                if (premiereBouteille.Prix != null)
                {
                    premierPrix = premiereBouteille.Prix.Value;
                }

                if (deuxiemeBouteille.Prix != null)
                {
                    deuxiemePrix = deuxiemeBouteille.Prix.Value;
                }

                resultat = premierPrix.CompareTo(deuxiemePrix);
                break;
            case "Région":
                resultat = string.Compare(
                    premiereBouteille.Region,
                    deuxiemeBouteille.Region,
                    true);
                break;
            case "Types":
                resultat = string.Compare(
                    premiereBouteille.Types,
                    deuxiemeBouteille.Types,
                    true);
                break;
        }

        if (comboBox_ordre.SelectedItem != null
            && comboBox_ordre.SelectedItem.ToString() == "Décroissant")
        {
            resultat = resultat * -1;
        }

        return resultat;
    }

    private void label5_Click(object sender, EventArgs e)
    {

    }
}

