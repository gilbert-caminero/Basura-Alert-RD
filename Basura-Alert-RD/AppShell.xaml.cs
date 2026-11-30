using System;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Services;
using Basura_Alert_RD.Views;

namespace Basura_Alert_RD;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        Routing.RegisterRoute(nameof(InicioPage), typeof(InicioPage));
        Routing.RegisterRoute(nameof(AlertasPage), typeof(AlertasPage));
        Routing.RegisterRoute(nameof(CrearAlertaPage), typeof(CrearAlertaPage));
        Routing.RegisterRoute(nameof(CrearPuntoPage), typeof(CrearPuntoPage));

        Navigated += OnShellNavigated;
    }

    private void OnShellNavigated(object? sender, ShellNavigatedEventArgs e)
    {
        bool estaEnLogin = e.Current?.Location?.OriginalString?.Contains("LoginPage", StringComparison.OrdinalIgnoreCase) == true;
        bool tieneUsuario = AlarmaService.UsuarioActual != null;

        FlyoutBehavior = (!estaEnLogin && tieneUsuario)
            ? FlyoutBehavior.Flyout
            : FlyoutBehavior.Disabled;
    }

    private async void OnCerrarSesionClicked(object? sender, EventArgs e)
    {
        try
        {
            FlyoutIsPresented = false;
            FlyoutBehavior = FlyoutBehavior.Disabled;
            AlarmaService.UsuarioActual = null;
            await GoToAsync("//LoginPage");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error al cerrar sesión", ex.Message, "OK");
        }
    }
}