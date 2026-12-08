using BellissimiVini.model;
using BellissimiVini.viewmodel;
using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class View : Form
{
    private readonly LoginViewModel modeleConnexion;
    private readonly StockViewModel modeleStock;
    private readonly StatistiqueViewModel modelStatistique;
    private readonly EmplacementViewModel modeleEmplacement;
    private readonly BouteilleViewModel modeleBouteilleCave;

    public View(
        LoginViewModel modeleConnexion,
        StockViewModel modeleStock,
        StatistiqueViewModel modelStatistique,
        EmplacementViewModel modeleEmplacement,
        BouteilleViewModel modeleBouteilleCave)
    {
        InitializeComponent();

        this.modeleConnexion = modeleConnexion;
        this.modeleStock = modeleStock;
        this.modelStatistique = modelStatistique;
        this.modeleEmplacement = modeleEmplacement;
        this.modeleBouteilleCave = modeleBouteilleCave;

        tbx_password.UseSystemPasswordChar = true;
        BackgroundImageLayout = ImageLayout.Zoom;

        string cheminImage = Path.Combine(
            Application.StartupPath,
            "Images",
            "fond-bordeaux.png");

        pictureBox1.Image = Image.FromFile(cheminImage);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.BackColor = Color.Transparent;
    }

    private void btn_login_Click(object? sender, EventArgs e)
    {
        modeleConnexion.NomUtilisateur = tbx_username.Text;
        modeleConnexion.MotDePasse = tbx_password.Text;

        modeleConnexion.SeConnecter();

        if (modeleConnexion.UtilisateurConnecte == null)
        {
            MessageBox.Show(
                modeleConnexion.Message,
                "Connexion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            return;
        }

        MainMenuView menuPrincipal = new MainMenuView(
            modeleStock,
            modelStatistique,
            modeleEmplacement,
            modeleBouteilleCave,
            modeleConnexion.UtilisateurConnecte.Id_Utilisateur);
        menuPrincipal.FormClosed += MenuPrincipal_FormClosed;

        Hide();
        menuPrincipal.Show();
    }

    private void MenuPrincipal_FormClosed(object? sender, FormClosedEventArgs e)
    {
        Close();
    }

    private void btn_close_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }

    private void View_Load(object sender, EventArgs e)
    {

    }
}
