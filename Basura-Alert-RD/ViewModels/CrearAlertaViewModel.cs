using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Models;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels;

public partial class CrearAlertaViewModel : ObservableObject, IQueryAttributable
{
    private AlarmaBasura _alertaEnEdicion;
    private int _idEditando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TituloPantalla))]
    [NotifyPropertyChangedFor(nameof(TextoBotonGuardar))]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    private bool esModoEdicion;

    public bool EsEdicion => EsModoEdicion;
    public string TituloPantalla => EsModoEdicion ? "Editar Alerta" : "Nueva Alerta";
    public string TextoBotonGuardar => EsModoEdicion ? "Guardar Cambios" : "Guardar Alerta";

    [ObservableProperty]
    private string titulo = string.Empty;

    [ObservableProperty]
    private string sector = string.Empty;

    [ObservableProperty]
    private string prioridad = "Media";

    [ObservableProperty]
    private string reportadoPor = string.Empty;

    [ObservableProperty]
    private string descripcion = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    private string mensajeError = string.Empty;

    public bool TieneError => !string.IsNullOrWhiteSpace(MensajeError);

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query != null && query.TryGetValue("Alerta", out var obj) && obj is AlarmaBasura alerta)
        {
            _alertaEnEdicion = alerta;
            _idEditando = alerta.Id;
            EsModoEdicion = true;

            Titulo = alerta.Titulo;
            Sector = alerta.Sector;
            Prioridad = string.IsNullOrWhiteSpace(alerta.NivelPrioridad) ? "Media" : alerta.NivelPrioridad;
            ReportadoPor = string.IsNullOrWhiteSpace(alerta.ReportadoPor)
                ? (AlarmaService.UsuarioActual?.NombreUsuario ?? "Ciudadano")
                : alerta.ReportadoPor;
            Descripcion = alerta.Descripcion ?? string.Empty;
            MensajeError = string.Empty;
        }
        else
        {
            LimpiarFormulario();
        }
    }

    [RelayCommand]
    private async Task GuardarAsync()
    {
        MensajeError = string.Empty;

        if (string.IsNullOrWhiteSpace(Titulo) || string.IsNullOrWhiteSpace(Sector))
        {
            MensajeError = "El título y el sector son obligatorios.";
            return;
        }

        string autor = string.IsNullOrWhiteSpace(ReportadoPor)
            ? (AlarmaService.UsuarioActual?.NombreUsuario ?? "Ciudadano")
            : ReportadoPor.Trim();

        try
        {
            if (EsModoEdicion && _alertaEnEdicion != null)
            {
                _alertaEnEdicion.Id = _idEditando;
                _alertaEnEdicion.ReportadoPor = autor;

                var res = await AlarmaService.ActualizarAlertaAsync(_alertaEnEdicion, Titulo, Sector, Descripcion, Prioridad);
                if (!res.Ok)
                {
                    MensajeError = res.Error;
                    return;
                }

                await Shell.Current.DisplayAlert("¡Éxito!", "La alerta ha sido actualizada correctamente.", "OK");
            }
            else
            {
                var res = await AlarmaService.EmitirAlarmaAsync(Titulo, Sector, autor, Descripcion, Prioridad);
                if (!res.Ok)
                {
                    MensajeError = res.Error;
                    return;
                }

                await Shell.Current.DisplayAlert("¡Éxito!", "La alerta ha sido guardada correctamente.", "OK");
            }

            await NavegacionHelper.RegresarAsync();
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message;
        }
    }

    [RelayCommand]
    private async Task EliminarAsync()
    {
        if (!EsModoEdicion || _alertaEnEdicion == null) return;

        try
        {
            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar eliminación",
                $"¿Deseas eliminar la alerta '{_alertaEnEdicion.Titulo}'?",
                "Sí", "No");

            if (confirmar)
            {
                await AlarmaService.EliminarAlarmaAsync(_alertaEnEdicion);
                await Shell.Current.DisplayAlert("Eliminado", "La alerta fue eliminada.", "OK");
                await NavegacionHelper.RegresarAsync();
            }
        }
        catch (Exception ex)
        {
            MensajeError = ex.Message;
        }
    }

    [RelayCommand]
    private async Task CancelarAsync()
    {
        await NavegacionHelper.RegresarAsync();
    }

    private void LimpiarFormulario()
    {
        _alertaEnEdicion = null;
        _idEditando = 0;
        EsModoEdicion = false;
        Titulo = string.Empty;
        Sector = string.Empty;
        Prioridad = "Media";
        ReportadoPor = AlarmaService.UsuarioActual?.NombreUsuario ?? string.Empty;
        Descripcion = string.Empty;
        MensajeError = string.Empty;
    }
}