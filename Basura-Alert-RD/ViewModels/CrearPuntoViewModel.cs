using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Basura_Alert_RD.Models;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels;

public partial class CrearPuntoViewModel : ObservableObject, IQueryAttributable
{
    private PuntoReciclaje _puntoEnEdicion;
    private int _idEditando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TituloPantalla))]
    [NotifyPropertyChangedFor(nameof(TextoBotonGuardar))]
    [NotifyPropertyChangedFor(nameof(EsEdicion))]
    private bool esModoEdicion;

    public bool EsEdicion => EsModoEdicion;
    public string TituloPantalla => EsModoEdicion ? "Editar Punto de Reciclaje" : "Nuevo Punto de Reciclaje";
    public string TextoBotonGuardar => EsModoEdicion ? "Guardar Cambios" : "Guardar Punto";

    [ObservableProperty]
    private string nombrePunto = string.Empty;

    [ObservableProperty]
    private string ubicacion = string.Empty;

    [ObservableProperty]
    private string horario = "8:00 AM - 5:00 PM";

    [ObservableProperty]
    private string tipoMaterial = "General";

    [ObservableProperty]
    private string creadoPor = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TieneError))]
    private string mensajeError = string.Empty;

    public bool TieneError => !string.IsNullOrWhiteSpace(MensajeError);

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query != null && query.TryGetValue("Punto", out var obj) && obj is PuntoReciclaje punto)
        {
            _puntoEnEdicion = punto;
            _idEditando = punto.Id;
            EsModoEdicion = true;

            NombrePunto = punto.NombrePunto;
            Ubicacion = punto.Ubicacion;
            Horario = string.IsNullOrWhiteSpace(punto.Horario) ? "8:00 AM - 5:00 PM" : punto.Horario;
            TipoMaterial = string.IsNullOrWhiteSpace(punto.TipoMaterial) ? "General" : punto.TipoMaterial;
            CreadoPor = string.IsNullOrWhiteSpace(punto.CreadoPor)
                ? (Preferences.Get("UsuarioActual", null) ?? AlarmaService.UsuarioActual?.NombreUsuario ?? "Ciudadano")
                : punto.CreadoPor;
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

        if (string.IsNullOrWhiteSpace(NombrePunto) || string.IsNullOrWhiteSpace(Ubicacion))
        {
            MensajeError = "El nombre del punto y la ubicación son obligatorios.";
            return;
        }

        string autor = !string.IsNullOrWhiteSpace(CreadoPor)
            ? CreadoPor.Trim()
            : (Preferences.Get("UsuarioActual", null) ?? AlarmaService.UsuarioActual?.NombreUsuario ?? "Ciudadano");

        try
        {
            if (EsModoEdicion && _puntoEnEdicion != null)
            {
                _puntoEnEdicion.Id = _idEditando;
                _puntoEnEdicion.CreadoPor = autor;

                var res = await AlarmaService.ActualizarPuntoReciclajeAsync(_puntoEnEdicion, NombrePunto, Ubicacion, Horario, TipoMaterial);
                if (!res.Ok)
                {
                    MensajeError = res.Error;
                    return;
                }

                await Shell.Current.DisplayAlert("¡Éxito!", "El punto de reciclaje ha sido actualizado correctamente.", "OK");
            }
            else
            {
                var res = await AlarmaService.AgregarPuntoReciclajeAsync(NombrePunto, Ubicacion, Horario, TipoMaterial, autor);
                if (!res.Ok)
                {
                    MensajeError = res.Error;
                    return;
                }

                await Shell.Current.DisplayAlert("¡Éxito!", "El punto de reciclaje ha sido guardado correctamente.", "OK");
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
        if (!EsModoEdicion || _puntoEnEdicion == null) return;

        try
        {
            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar eliminación",
                $"¿Deseas eliminar el punto '{_puntoEnEdicion.NombrePunto}'?",
                "Sí", "No");

            if (confirmar)
            {
                await AlarmaService.EliminarPuntoReciclajeAsync(_puntoEnEdicion);
                await Shell.Current.DisplayAlert("Eliminado", "El punto de reciclaje fue eliminado.", "OK");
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
        _puntoEnEdicion = null;
        _idEditando = 0;
        EsModoEdicion = false;
        NombrePunto = string.Empty;
        Ubicacion = string.Empty;
        Horario = "8:00 AM - 5:00 PM";
        TipoMaterial = "General";
        CreadoPor = Preferences.Get("UsuarioActual", null) ?? AlarmaService.UsuarioActual?.NombreUsuario ?? string.Empty;
        MensajeError = string.Empty;
    }
}