using BellissimiVini.view;
using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class MainMenuView : Form
{
    private readonly StockViewModel _stockViewModel;
    public MainMenuView(StockViewModel stockViewModel)
    {
        InitializeComponent();
        _stockViewModel = stockViewModel;

        string cheminImage = Path.Combine(
            Application.StartupPath,
            "Images",
            "fond-bordeaux.png");

        pictureBox1.Image = Image.FromFile(cheminImage);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.SendToBack();
        BackgroundImageLayout = ImageLayout.Zoom;
    }
    private void btn_stock_Click(object sender, EventArgs e)
    {

        var stockView = new StockView(_stockViewModel);
        stockView.FormClosed += (_, _) =>
        {
            Show();
            Activate();
        };

        Hide();
        stockView.Show(this);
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

        var export = new Exportdedonnees();
        export.FormClosed += (_, _) =>
        {
            Show();
            Activate();
        };

        Hide();
        export.Show(this);
    }
}

