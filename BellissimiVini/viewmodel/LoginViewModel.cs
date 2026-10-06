using BellissimiVini.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BellissimiVini.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly UserModel _userModel;

    public LoginViewModel(UserModel userModel)
    {
        _userModel = userModel;
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string username = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginCommand))]
    private string password = string.Empty;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private User? authenticatedUser;

    private bool CanLogin() => !IsBusy
        && !string.IsNullOrWhiteSpace(Username)
        && !string.IsNullOrWhiteSpace(Password);

    [RelayCommand(CanExecute = nameof(CanLogin))]
    private async Task LoginAsync()
    {
        IsBusy = true;
        StatusMessage = string.Empty;
        LoginCommand.NotifyCanExecuteChanged();

        try
        {
            AuthenticatedUser = await _userModel.AuthenticateAsync(Username.Trim(), Password);
            StatusMessage = AuthenticatedUser is null
                ? "Nom d’utilisateur ou mot de passe incorrect."
                : $"Connexion réussie. Bonjour {AuthenticatedUser.email}.";
            
        }
        catch (Exception exception)
        {
            AuthenticatedUser = null;
            StatusMessage = $"Échec de connexion à la base de données : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
            LoginCommand.NotifyCanExecuteChanged();
        }
    }
}
