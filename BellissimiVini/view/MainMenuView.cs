using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class MainMenuView : Form
{
    private readonly StockViewModel _stockViewModel;
    public MainMenuView(StockViewModel stockViewModel)
    {
        InitializeComponent();
        _stockViewModel = stockViewModel;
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

    private void btn_close_Click(object sender, EventArgs e)
    {
        Application.Exit();
    }
}

    