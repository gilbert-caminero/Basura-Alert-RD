using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Models;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels
{
    public partial class AlertasViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<AlarmaBasura> alertas;

        [ObservableProperty]
        private ObservableCollection<PuntoReciclaje> puntosReciclaje;

        public AlertasViewModel()
        {
            Alertas = AlarmaService.Alertas;
            PuntosReciclaje = AlarmaService.PuntosReciclaje;
        }

        // Tocar una alerta para abrir el formulario en modo edición
        [RelayCommand]
        private async Task TocarAlertaAsync(AlarmaBasura alerta)
        {
            if (alerta == null) return;

            var navParam = new Dictionary<string, object> { { "Alarma", alerta } };
            await Shell.Current.GoToAsync(nameof(Views.CrearAlertaPage), navParam);

            // Refresca la lista al volver para mostrar los cambios actualizados
            var temp = Alertas;
            Alertas = null;
            Alertas = temp;
        }

        // Tocar un punto de reciclaje para abrir el formulario en modo edición
        [RelayCommand]
        private async Task TocarPuntoAsync(PuntoReciclaje punto)
        {
            if (punto == null) return;

            var navParam = new Dictionary<string, object> { { "Punto", punto } };
            await Shell.Current.GoToAsync(nameof(Views.CrearPuntoPage), navParam);

            // Refresca la lista al volver
            var temp = PuntosReciclaje;
            PuntosReciclaje = null;
            PuntosReciclaje = temp;
        }

        [RelayCommand]
        private async Task IrACrearAlertaAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.CrearAlertaPage));
        }

        [RelayCommand]
        private async Task IrACrearPuntoAsync()
        {
            await Shell.Current.GoToAsync(nameof(Views.CrearPuntoPage));
        }

        // Botón de borrar al lado de cada alerta (con confirmación)
        [RelayCommand]
        private async Task EliminarAlertaFilaAsync(AlarmaBasura alerta)
        {
            if (alerta == null) return;

            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar eliminación",
                $"¿Deseas eliminar la alerta '{alerta.Titulo}'?",
                "Sí", "No");

            if (confirmar)
            {
                await AlarmaService.EliminarAlarmaAsync(alerta);
            }
        }

        // Botón de borrar al lado de cada punto (con confirmación)
        [RelayCommand]
        private async Task EliminarPuntoFilaAsync(PuntoReciclaje punto)
        {
            if (punto == null) return;

            bool confirmar = await Shell.Current.DisplayAlert(
                "Confirmar eliminación",
                $"¿Deseas eliminar el punto '{punto.NombrePunto}'?",
                "Sí", "No");

            if (confirmar)
            {
                await AlarmaService.EliminarPuntoReciclajeAsync(punto);
            }
        }
    }
}