using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels;

public partial class InicioViewModel : ObservableObject
{
    [ObservableProperty]
    private string usuarioTexto = "Usuario activo";

    [ObservableProperty]
    private string resumenEstado = "0 alerta(s) · 0 punto(s)";

    [ObservableProperty]
    private string resumenBloqueos = "Notificaciones: sin autores bloqueados";

    public InicioViewModel()
    {
        RefrescarResumen();
    }

    public void RefrescarResumen()
    {
        var actual = AlarmaService.UsuarioActual;
        string nombreUsuario = Preferences.Get("UsuarioActual", actual?.NombreUsuario ?? "Usuario activo");

        UsuarioTexto = actual != null
            ? $"{actual.NombreUsuario} ({actual.Rol})"
            : nombreUsuario;

        int totalAlertas = AlarmaService.Alertas?.Count ?? 0;
        int totalPuntos = AlarmaService.PuntosReciclaje?.Count ?? 0;
        ResumenEstado = $"{totalAlertas} alerta(s) · {totalPuntos} punto(s) de reciclaje";

        var bloqueados = AlertasViewModel.ObtenerBloqueadosDelUsuario(nombreUsuario);
        ResumenBloqueos = bloqueados.Count == 0
            ? "Notificaciones: sin autores bloqueados"
            : $"Notificaciones silenciadas de: {string.Join(", ", bloqueados)}";
    }

    [RelayCommand]
    private async Task IrACrearAlertaAsync()
    {
        await NavegarSeguroAsync(nameof(Views.CrearAlertaPage));
    }

    [RelayCommand]
    private async Task IrACrearPuntoAsync()
    {
        await NavegarSeguroAsync(nameof(Views.CrearPuntoPage));
    }

    [RelayCommand]
    private async Task IrAAlertasAsync()
    {
        await NavegarSeguroAsync(nameof(Views.AlertasPage));
    }

    private async Task NavegarSeguroAsync(string ruta)
    {
        try
        {
            await Shell.Current.GoToAsync(ruta);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error de navegación", ex.Message, "OK");
        }
    }
}