using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Models;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels
{
    [QueryProperty(nameof(PuntoExistente), "Punto")]
    public partial class CrearPuntoViewModel : ObservableObject
    {
        private PuntoReciclaje _puntoExistente;

        public PuntoReciclaje PuntoExistente
        {
            get => _puntoExistente;
            set
            {
                SetProperty(ref _puntoExistente, value);
                if (_puntoExistente != null)
                {
                    // MODO EDICIÓN
                    IsEditing = true;
                    TituloPagina = "Editar Punto de Reciclaje";
                    NombrePunto = _puntoExistente.NombrePunto;
                    Ubicacion = _puntoExistente.Ubicacion;
                    Horario = _puntoExistente.Horario;
                }
                else
                {
                    // MODO CREACIÓN (Formulario limpio)
                    IsEditing = false;
                    TituloPagina = "Nuevo Punto de Reciclaje";
                    LimpiarFormularioInterno();
                }
            }
        }

        [ObservableProperty]
        private string tituloPagina = "Nuevo Punto de Reciclaje";

        [ObservableProperty]
        private bool isEditing;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(NombreError))]
        [NotifyPropertyChangedFor(nameof(HasNombreError))]
        private string nombrePunto = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(UbicacionError))]
        [NotifyPropertyChangedFor(nameof(HasUbicacionError))]
        private string ubicacion = string.Empty;

        [ObservableProperty]
        private string horario = string.Empty;

        // Propiedades para las validaciones y textos de error en rojo
        public bool HasNombreError => string.IsNullOrWhiteSpace(NombrePunto);
        public string NombreError => HasNombreError ? "El nombre del punto es obligatorio." : string.Empty;

        public bool HasUbicacionError => string.IsNullOrWhiteSpace(Ubicacion);
        public string UbicacionError => HasUbicacionError ? "La ubicación o dirección es obligatoria." : string.Empty;

        [RelayCommand]
        private async Task GuardarPuntoAsync()
        {
            OnPropertyChanged(nameof(HasNombreError));
            OnPropertyChanged(nameof(NombreError));
            OnPropertyChanged(nameof(HasUbicacionError));
            OnPropertyChanged(nameof(UbicacionError));

            if (HasNombreError || HasUbicacionError)
            {
                return; // Bloquea si hay campos obligatorios vacíos
            }

            if (IsEditing && PuntoExistente != null)
            {
                // Actualizar registro existente
                PuntoExistente.NombrePunto = NombrePunto.Trim();
                PuntoExistente.Ubicacion = Ubicacion.Trim();
                PuntoExistente.Horario = string.IsNullOrWhiteSpace(Horario) ? "8:00 AM - 5:00 PM" : Horario.Trim();

                await Shell.Current.DisplayAlert("¡Éxito!", "Punto de reciclaje actualizado correctamente.", "OK");
            }
            else
            {
                // Crear nuevo registro
                await AlarmaService.AgregarPuntoReciclajeAsync(
                    NombrePunto.Trim(),
                    Ubicacion.Trim(),
                    string.IsNullOrWhiteSpace(Horario) ? "8:00 AM - 5:00 PM" : Horario.Trim()
                );

                await Shell.Current.DisplayAlert("¡Éxito!", "Punto de reciclaje creado correctamente.", "OK");
            }

            // Regresar a la pantalla anterior
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task EliminarPuntoFormularioAsync()
        {
            if (PuntoExistente == null) return;

            bool confirmar = await Shell.Current.DisplayAlert("Confirmar eliminación", "¿Estás seguro de que deseas eliminar este punto de reciclaje?", "Sí", "No");
            if (confirmar)
            {
                await AlarmaService.EliminarPuntoReciclajeAsync(PuntoExistente);
                await Shell.Current.DisplayAlert("Eliminado", "El punto de reciclaje fue eliminado.", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }

        private void LimpiarFormularioInterno()
        {
            NombrePunto = string.Empty;
            Ubicacion = string.Empty;
            Horario = string.Empty;

            OnPropertyChanged(nameof(HasNombreError));
            OnPropertyChanged(nameof(NombreError));
            OnPropertyChanged(nameof(HasUbicacionError));
            OnPropertyChanged(nameof(UbicacionError));
        }
    }
}