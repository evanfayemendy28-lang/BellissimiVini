using BellissimiVini.view;
using BellissimiVini.viewmodel;
using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class MainMenuView : Form
{
    private readonly StockViewModel _stockViewModel;
    private readonly StatistiqueViewModel _statistiqueViewModel;
    private readonly EmplacementViewModel _emplacementViewModel;
    private readonly BouteilleViewModel _bouteilleViewModel;
    private readonly int _idUtilisateur;

    public bool DeconnexionDemandee { get; private set; }

    public MainMenuView(StockViewModel stockViewModel, StatistiqueViewModel statistiqueViewModel, EmplacementViewModel emplacementViewModel, BouteilleViewModel bouteilleViewModel, int idUtilisateur)
    {
        InitializeComponent();
        DoubleBuffered = true;
        BackColor = Color.FromArgb(64, 20, 32);
        _stockViewModel = stockViewModel;
        _statistiqueViewModel = statistiqueViewModel;
        _emplacementViewModel = emplacementViewModel;
        _bouteilleViewModel = bouteilleViewModel;
        _idUtilisateur = idUtilisateur;
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;

        string cheminImage = Path.Combine(
            Application.StartupPath,
            "Images",
            "fond-bordeaux.png");

        pictureBox1.Image = Image.FromFile(cheminImage);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.SendToBack();
        BackgroundImageLayout = ImageLayout.Stretch;
    }
    private void btn_stock_Click(object sender, EventArgs e)
    {

        using var stockView = new StockView(_stockViewModel);
        stockView.ShowDialog(this);
    }

    private void btn_close_Click_1(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void MainMenuView_Load(object sender, EventArgs e)
    {

    }

    private void btn_export_Click(object sender, EventArgs e)
    {

        using var export = new Exportdedonnees();
        export.ShowDialog(this);
    }

    private void btn_deconnexion_Click(object? sender, EventArgs e)
    {
        DeconnexionDemandee = true;
        Close();
    }

    private void btn_statistic_Click(object sender, EventArgs e)
    {
        var statistiqueView = new StatistiqueView(_statistiqueViewModel);
        statistiqueView.FormClosed += (_, _) =>
        {
            Show();
            Activate();
        };

        Hide();
        statistiqueView.Show(this);
    }

    private void btn_gestion_comptes_Click(object sender, EventArgs e)
    {
        
    }

    private void btn_gestion_Click(object sender, EventArgs e)
    {
        var gestionCaveView = new GestionCaveView(
            _emplacementViewModel,
            _bouteilleViewModel,
            _idUtilisateur);
        gestionCaveView.FormClosed += (_, _) =>
        {
            Show();
            Activate();
        };

        Hide();
        gestionCaveView.Show(this);
    }
}

