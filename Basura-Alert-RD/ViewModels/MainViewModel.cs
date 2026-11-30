using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Models;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<AlarmaBasura> alertasRecientes = new();

    [ObservableProperty]
    private bool estaCargando;

    public MainViewModel()
    {
        AlertasRecientes = AlarmaService.Alertas;
    }

    [RelayCommand]
    private async Task CargarAlertasAsync()
    {
        if (EstaCargando) return;
        EstaCargando = true;
        try
        {
            await AlarmaService.InicializarAsync();
            AlertasRecientes = AlarmaService.Alertas;
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    private async Task IrAAlertasAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.AlertasPage));
    }

    [RelayCommand]
    private async Task IrACrearAlertaAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.CrearAlertaPage));
    }
}