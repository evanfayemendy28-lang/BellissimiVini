using BellissimiVini.ViewModels;

namespace BellissimiVini;

public partial class MainMenuView : Form
{
    private readonly StockViewModel _stockViewModel;

    public MainMenuView(StockViewModel stockViewModel)
    {
        InitializeComponent();
        _stockViewModel = stockViewModel ?? throw new ArgumentNullException(nameof(stockViewModel));
        btn_close.Click += (_, _) => Application.Exit();
    }

    private void MainMenuView_Load(object? sender, EventArgs e)
    {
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
}
