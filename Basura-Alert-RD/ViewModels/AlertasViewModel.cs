using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Basura_Alert_RD.Models;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels;

public partial class AlertasViewModel : ObservableObject
{
    private static readonly Dictionary<string, HashSet<string>> _bloqueadosPorUsuario = new(StringComparer.OrdinalIgnoreCase);
    private static readonly Dictionary<string, bool> _switchPorUsuario = new(StringComparer.OrdinalIgnoreCase);

    private bool _sincronizandoSwitch;

    public ObservableCollection<AlarmaBasura> AlertasVisibles { get; } = new();
    public ObservableCollection<PuntoReciclaje> PuntosVisibles { get; } = new();
    public ObservableCollection<PuntoReciclaje> PuntosReciclaje => AlarmaService.PuntosReciclaje;

    [ObservableProperty]
    private bool ocultarAlertasDeBloqueados;

    [ObservableProperty]
    private string resumenBloqueados = string.Empty;

    public AlertasViewModel()
    {
        RefrescarDatos();
    }

    private static string ObtenerUsuarioActivo()
    {
        string usuario = Preferences.Get("UsuarioActual", string.Empty);
        if (string.IsNullOrWhiteSpace(usuario))
            usuario = AlarmaService.UsuarioActual?.NombreUsuario ?? "Invitado";

        return usuario.Trim();
    }

    public static IReadOnlyCollection<string> ObtenerBloqueadosDelUsuario(string? usuario = null)
    {
        string usuarioActivo = string.IsNullOrWhiteSpace(usuario)
            ? ObtenerUsuarioActivo()
            : usuario.Trim();

        return ObtenerConjuntoBloqueados(usuarioActivo);
    }

    private static HashSet<string> ObtenerConjuntoBloqueados(string usuarioActivo)
    {
        if (!_bloqueadosPorUsuario.TryGetValue(usuarioActivo, out var set))
        {
            set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            _bloqueadosPorUsuario[usuarioActivo] = set;
        }
        return set;
    }

    private static bool ObtenerEstadoSwitchUsuario(string usuarioActivo)
    {
        return _switchPorUsuario.TryGetValue(usuarioActivo, out bool estado) && estado;
    }

    partial void OnOcultarAlertasDeBloqueadosChanged(bool value)
    {
        if (_sincronizandoSwitch) return;

        string usuarioActivo = ObtenerUsuarioActivo();
        _switchPorUsuario[usuarioActivo] = value;
        AplicarFiltroActual();
    }

    private void AsegurarDatosIniciales()
    {
        if (AlarmaService.Alertas.Count == 0)
        {
            AlarmaService.Alertas.Add(new AlarmaBasura
            {
                Titulo = "Contenedor desbordado",
                NivelPrioridad = "Media",
                Sector = "Calle Los Pinos",
                Descripcion = "Contenedor lleno antes del paso del camión",
                ReportadoPor = "Vecino",
                FechaHora = DateTime.Now
            });

            AlarmaService.Alertas.Add(new AlarmaBasura
            {
                Titulo = "Acumulación en vía",
                NivelPrioridad = "Alta",
                Sector = "Palacio de Engombe",
                Descripcion = "Residuos sólidos acumulados en la esquina",
                ReportadoPor = "Admin",
                FechaHora = DateTime.Now.AddHours(-12)
            });
        }

        foreach (var punto in AlarmaService.PuntosReciclaje)
        {
            if (string.IsNullOrWhiteSpace(punto.CreadoPor))
                punto.CreadoPor = "Admin";
        }
    }

    private void AplicarFiltroActual()
    {
        AsegurarDatosIniciales();

        string usuarioActivo = ObtenerUsuarioActivo();
        var bloqueados = ObtenerConjuntoBloqueados(usuarioActivo);

        AlertasVisibles.Clear();
        foreach (var alerta in AlarmaService.Alertas)
        {
            bool autorBloqueado = !string.IsNullOrWhiteSpace(alerta.ReportadoPor) &&
                                  bloqueados.Contains(alerta.ReportadoPor.Trim());

            if (OcultarAlertasDeBloqueados && autorBloqueado)
                continue;

            AlertasVisibles.Add(alerta);
        }

        PuntosVisibles.Clear();
        foreach (var punto in AlarmaService.PuntosReciclaje)
        {
            string autorPunto = string.IsNullOrWhiteSpace(punto.CreadoPor) ? "Admin" : punto.CreadoPor.Trim();
            bool autorBloqueado = bloqueados.Contains(autorPunto);

            if (OcultarAlertasDeBloqueados && autorBloqueado)
                continue;

            PuntosVisibles.Add(punto);
        }

        ResumenBloqueados = bloqueados.Count == 0
            ? $"Usuario ({usuarioActivo}): ningún usuario bloqueado"
            : $"Usuario ({usuarioActivo}) bloqueó a: {string.Join(", ", bloqueados)}";
    }

    public void RefrescarDatos()
    {
        string usuarioActivo = ObtenerUsuarioActivo();

        _sincronizandoSwitch = true;
        OcultarAlertasDeBloqueados = ObtenerEstadoSwitchUsuario(usuarioActivo);
        _sincronizandoSwitch = false;

        AplicarFiltroActual();
    }

    [RelayCommand]
    private async Task IrACrearAlertaAsync()
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(Views.CrearAlertaPage));
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task IrACrearPuntoAsync()
    {
        try
        {
            await Shell.Current.GoToAsync(nameof(Views.CrearPuntoPage));
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task TocarAlertaAsync(AlarmaBasura alerta)
    {
        if (alerta == null) return;

        try
        {
            await Shell.Current.GoToAsync(nameof(Views.CrearAlertaPage), true, new Dictionary<string, object>
            {
                { "Alerta", alerta }
            });
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task EliminarAlertaFilaAsync(AlarmaBasura alerta)
    {
        if (alerta == null) return;

        try
        {
            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar",
                $"¿Eliminar la alerta '{alerta.Titulo}'?",
                "Sí", "No");

            if (confirmar)
            {
                await AlarmaService.EliminarAlarmaAsync(alerta);
                AlertasVisibles.Remove(alerta);
                AplicarFiltroActual();
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task TocarPuntoAsync(PuntoReciclaje punto)
    {
        if (punto == null) return;

        try
        {
            await Shell.Current.GoToAsync(nameof(Views.CrearPuntoPage), true, new Dictionary<string, object>
            {
                { "Punto", punto }
            });
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task EliminarPuntoFilaAsync(PuntoReciclaje punto)
    {
        if (punto == null) return;

        try
        {
            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar",
                $"¿Eliminar el punto '{punto.NombrePunto}'?",
                "Sí", "No");

            if (confirmar)
            {
                await AlarmaService.EliminarPuntoReciclajeAsync(punto);
                PuntosVisibles.Remove(punto);
                AplicarFiltroActual();
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task AlternarBloqueoUsuarioAsync(string autor)
    {
        string objetivo = string.IsNullOrWhiteSpace(autor) ? "Admin" : autor.Trim();

        try
        {
            string usuarioActivo = ObtenerUsuarioActivo();
            var bloqueados = ObtenerConjuntoBloqueados(usuarioActivo);

            bool ahoraBloqueado;
            if (bloqueados.Contains(objetivo))
            {
                bloqueados.Remove(objetivo);
                ahoraBloqueado = false;
            }
            else
            {
                bloqueados.Add(objetivo);
                ahoraBloqueado = true;
            }

            AplicarFiltroActual();

            string msg = ahoraBloqueado
                ? $"Todas las alertas y puntos de '{objetivo}' bloqueados para '{usuarioActivo}'."
                : $"Alertas y puntos de '{objetivo}' desbloqueados para '{usuarioActivo}'.";
            await Shell.Current.DisplayAlert("Notificaciones", msg, "OK");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task VolverAsync()
    {
        await NavegacionHelper.RegresarAsync("//InicioPage");
    }
}