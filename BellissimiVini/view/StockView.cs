using BellissimiVini.Models;
using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class StockView : Form
{

    private readonly StockViewModel modeleVue;

    public StockView(StockViewModel viewModel)
    {
        BackgroundImageLayout = ImageLayout.Zoom;
        InitializeComponent();

        modeleVue = viewModel;

        modeleVue.PropertyChanged += ModeleVue_PropertyChanged;
        btn_close.Click += BoutonQuitter_Click;
        btn_back.Click += BoutonRetour_Click;
    }

    private void ModeleVue_PropertyChanged(object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StockViewModel.Bouteilles))
        {
            tableauBouteilles.DataSource = modeleVue.Bouteilles;
        }

        if (e.PropertyName == nameof(StockViewModel.MessageStatut))
        {
            messageStatut.Text = modeleVue.MessageStatut;
        }
    }

    private void stock_Load(object sender, EventArgs e)
    {
        comboBox_Type.DataSource = modeleVue.ChampsRecherche;
        comboBox_Type.SelectedIndex = 0;
        modeleVue.ChargerBouteilles();
    }

    private void comboBox_Type_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (comboBox_Type.SelectedItem is string champChoisi)
        {
            modeleVue.ChampRecherche = champChoisi;
        }
    }

    private void textBox_recherche_TextChanged(object sender, EventArgs e)
    {
        modeleVue.MotCle = textBox_recherche.Text;
    }

    private void bouton_recherche_Click(object sender, EventArgs e)
    {
        modeleVue.RechercherBouteilles();
    }

    private void bouton_effacer_Click(object sender, EventArgs e)
    {
        textBox_recherche.Clear();
        comboBox_Type.SelectedIndex = 0;
        comboBox_Trie.SelectedIndex = -1;
        modeleVue.EffacerRecherche();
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
        
    }

    private void comboBox_ordre_SelectedIndexChanged(object sender, EventArgs e)
    {
        
    }
}
