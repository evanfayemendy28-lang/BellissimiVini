using BellissimiVini.ViewModels;


namespace BellissimiVini;

public partial class View : Form
{
    private readonly LoginViewModel _viewModel;
    private MainMenuView? _mainMenuView;

    public View(LoginViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        tbx_password.UseSystemPasswordChar = true;

        var statusLabel = new Label
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 11F),
            Location = new Point(btn_login.Left, btn_login.Bottom + 8),
            MaximumSize = new Size(btn_login.Width, 0),
            ForeColor = Color.Firebrick
        };
        Controls.Add(statusLabel);

        tbx_username.DataBindings.Add(nameof(TextBox.Text), _viewModel,
            nameof(LoginViewModel.Username), false, DataSourceUpdateMode.OnPropertyChanged);
        tbx_password.DataBindings.Add(nameof(TextBox.Text), _viewModel,
            nameof(LoginViewModel.Password), false, DataSourceUpdateMode.OnPropertyChanged);
        statusLabel.DataBindings.Add(nameof(Label.Text), _viewModel,
            nameof(LoginViewModel.StatusMessage));

        btn_login.Enabled = _viewModel.LoginCommand.CanExecute(null);
        _viewModel.LoginCommand.CanExecuteChanged += (_, _) =>
            btn_login.Enabled = _viewModel.LoginCommand.CanExecute(null);
        btn_login.Click += (_, _) => _viewModel.LoginCommand.Execute(null);
        btn_close.Click += (_, _) => Close();
        _viewModel.PropertyChanged += ViewModel_PropertyChanged;
    }

    private void ViewModel_PropertyChanged(object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(LoginViewModel.AuthenticatedUser)
            || _viewModel.AuthenticatedUser is null
            || _mainMenuView is not null)
        {
            return;
        }

        _mainMenuView = new MainMenuView();
        _mainMenuView.FormClosed += (_, _) => Close();
        Hide();
        _mainMenuView.Show();
    }

    private void View_Load(object? sender, EventArgs e)
    {
    }

    private void btn_close_Click(object sender, EventArgs e)
    {

    }
}
