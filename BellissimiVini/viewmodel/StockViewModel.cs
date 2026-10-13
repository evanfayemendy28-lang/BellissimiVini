using BellissimiVini.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BellissimiVini.ViewModels;

public partial class StockViewModel : ObservableObject
{
    private readonly BouteilleModel _bouteilleModel;

    public StockViewModel(BouteilleModel bouteilleModel)
    {
        _bouteilleModel = bouteilleModel ?? throw new ArgumentNullException(nameof(bouteilleModel));
    }

    public IReadOnlyList<string> SearchFields { get; } =
    [
        "Tous les champs",
        "Identifiant",
        "Code-barres",
        "Nom",
        "Description",
        "Prix",
        "Région",
        "Types"
    ];

    [ObservableProperty]
    private ObservableCollection<Bouteille> bouteilles = new();

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoadBouteillesCommand))]
    [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetSearchCommand))]
    private bool isLoading;

    [ObservableProperty]
    private string searchKeyword = string.Empty;

    [ObservableProperty]
    private string selectedSearchField = "Tous les champs";

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private async Task LoadBouteillesAsync()
    {
        await LoadAsync(
            () => _bouteilleModel.GetAllAsync(),
            "Chargement des bouteilles…",
            count => $"{count} bouteille(s) dans le stock.");
    }

    [RelayCommand(CanExecute = nameof(CanSearch))]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchKeyword))
        {
            await LoadBouteillesAsync();
            return;
        }

        await LoadAsync(
            () => _bouteilleModel.SearchAsync(SearchKeyword.Trim(), SelectedSearchField),
            "Recherche en cours…",
            count => $"{count} résultat(s)."
        );
    }

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private async Task ResetSearchAsync()
    {
        SearchKeyword = string.Empty;
        SelectedSearchField = SearchFields[0];
        await LoadBouteillesAsync();
    }

    private bool CanLoad() => !IsLoading;

    private bool CanSearch() => !IsLoading
        && SearchFields.Contains(SelectedSearchField, StringComparer.Ordinal);

    private async Task LoadAsync(
        Func<Task<IReadOnlyList<Bouteille>>> load,
        string loadingMessage,
        Func<int, string> successMessage)
    {
        IsLoading = true;
        StatusMessage = loadingMessage;

        try
        {
            var result = await load();
            Bouteilles = new ObservableCollection<Bouteille>(result);
            StatusMessage = successMessage(Bouteilles.Count);
        }
        catch (Exception exception)
        {
            Bouteilles = new ObservableCollection<Bouteille>();
            StatusMessage = $"Impossible de charger le stock : {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
