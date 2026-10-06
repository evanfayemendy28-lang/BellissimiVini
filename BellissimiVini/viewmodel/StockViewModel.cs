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
        _bouteilleModel = bouteilleModel;
    }

    [ObservableProperty]
    private ObservableCollection<Bouteille> bouteilles = new();

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool isLoading;

    [RelayCommand]
    private async Task LoadBouteillesAsync()
    {
        IsLoading = true;
        StatusMessage = "Chargement des bouteilles…";

        try
        {
            Bouteilles = new ObservableCollection<Bouteille>(
                await _bouteilleModel.GetAllAsync());
            StatusMessage = $"{Bouteilles.Count} bouteille(s) dans le stock.";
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
