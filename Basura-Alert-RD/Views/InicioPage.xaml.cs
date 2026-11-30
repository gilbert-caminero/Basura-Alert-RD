using System;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Services;
using Basura_Alert_RD.ViewModels;

namespace Basura_Alert_RD.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Shell.Current != null && AlarmaService.UsuarioActual != null)
        {
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Flyout;
        }

        try
        {
            await AlarmaService.InicializarAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Aviso de base de datos", ex.Message, "OK");
        }

        if (BindingContext is InicioViewModel vm)
            vm.RefrescarResumen();
    }

    private async void OnCerrarSesionClicked(object sender, EventArgs e)
    {
        if (Shell.Current != null)
        {
            Shell.Current.FlyoutIsPresented = false;
            Shell.Current.FlyoutBehavior = FlyoutBehavior.Disabled;
        }

        AlarmaService.UsuarioActual = null;
        await Shell.Current.GoToAsync("//LoginPage");
    }
}