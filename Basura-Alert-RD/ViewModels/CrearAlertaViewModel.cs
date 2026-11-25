using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Models;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels
{
    [QueryProperty(nameof(AlarmaExistente), "Alarma")]
    public partial class CrearAlertaViewModel : ObservableObject
    {
        private AlarmaBasura _alarmaExistente;

        public AlarmaBasura AlarmaExistente
        {
            get => _alarmaExistente;
            set
            {
                SetProperty(ref _alarmaExistente, value);
                if (_alarmaExistente != null)
                {
                    // Modo Edición
                    IsEditing = true;
                    TituloPagina = "Editar Alerta Ciudadana";
                    Titulo = _alarmaExistente.Titulo;
                    Ubicacion = _alarmaExistente.Sector;
                    Descripcion = _alarmaExistente.Descripcion;
                    ReportadoPor = _alarmaExistente.ReportadoPor;
                }
                else
                {
                    // Modo Creación
                    IsEditing = false;
                    TituloPagina = "Nueva Alerta Ciudadana";
                    LimpiarFormularioInterno();
                }
            }
        }

        [ObservableProperty]
        private string tituloPagina = "Nueva Alerta Ciudadana";

        [ObservableProperty]
        private bool isEditing;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TituloError))]
        [NotifyPropertyChangedFor(nameof(HasTituloError))]
        private string titulo = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(UbicacionError))]
        [NotifyPropertyChangedFor(nameof(HasUbicacionError))]
        private string ubicacion = string.Empty;

        [ObservableProperty]
        private string descripcion = string.Empty;

        [ObservableProperty]
        private string reportadoPor = "Admin";

        // Validaciones inline
        public bool HasTituloError => string.IsNullOrWhiteSpace(Titulo);
        public string TituloError => HasTituloError ? "El título de la alerta es obligatorio." : string.Empty;

        public bool HasUbicacionError => string.IsNullOrWhiteSpace(Ubicacion);
        public string UbicacionError => HasUbicacionError ? "Debes indicar la ubicación del reporte." : string.Empty;

        [RelayCommand]
        private async Task GuardarAlertaAsync()
        {
            OnPropertyChanged(nameof(HasTituloError));
            OnPropertyChanged(nameof(TituloError));
            OnPropertyChanged(nameof(HasUbicacionError));
            OnPropertyChanged(nameof(UbicacionError));

            if (HasTituloError || HasUbicacionError)
            {
                return;
            }

            if (IsEditing && AlarmaExistente != null)
            {
                // Actualizar registro existente
                AlarmaExistente.Titulo = Titulo.Trim();
                AlarmaExistente.Sector = Ubicacion.Trim();
                AlarmaExistente.Descripcion = Descripcion?.Trim() ?? string.Empty;
                AlarmaExistente.ReportadoPor = string.IsNullOrWhiteSpace(ReportadoPor) ? "Anónimo" : ReportadoPor.Trim();

                await Shell.Current.DisplayAlert("¡Éxito!", "La alerta ha sido actualizada correctamente.", "OK");
            }
            else
            {
                // Crear nuevo registro
                var nuevaAlerta = new AlarmaBasura
                {
                    Id = Guid.NewGuid().ToString(),
                    Titulo = Titulo.Trim(),
                    Sector = Ubicacion.Trim(),
                    Descripcion = Descripcion?.Trim() ?? string.Empty,
                    ReportadoPor = string.IsNullOrWhiteSpace(ReportadoPor) ? "Anónimo" : ReportadoPor.Trim(),
                    FechaHora = DateTime.Now,
                    Fecha = DateTime.Now
                };

                AlarmaService.Alertas.Insert(0, nuevaAlerta);
                await Shell.Current.DisplayAlert("¡Éxito!", "La alerta ha sido creada correctamente.", "OK");
            }

            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        private async Task EliminarAlertaFormularioAsync()
        {
            if (AlarmaExistente == null) return;

            bool confirmar = await Shell.Current.DisplayAlert("Confirmar eliminación", "¿Estás seguro de que deseas eliminar esta alerta?", "Sí", "No");
            if (confirmar)
            {
                await AlarmaService.EliminarAlarmaAsync(AlarmaExistente);
                await Shell.Current.DisplayAlert("Eliminado", "La alerta fue eliminada.", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }

        private void LimpiarFormularioInterno()
        {
            Titulo = string.Empty;
            Ubicacion = string.Empty;
            Descripcion = string.Empty;
            ReportadoPor = "Admin";
        }
    }
}