using System;
using Microsoft.Maui.Controls;
using Basura_Alert_RD.Services;
using Basura_Alert_RD.ViewModels;

namespace Basura_Alert_RD.Views;

public partial class AlertasPage : ContentPage
{
    public AlertasPage()
    {
        InitializeComponent();
        BindingContext = new AlertasViewModel();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            await AlarmaService.InicializarAsync();

            if (BindingContext is AlertasViewModel vm)
            {
                vm.RefrescarDatos();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error al cargar", ex.Message, "OK");
        }
    }

    protected override bool OnBackButtonPressed()
    {
        Dispatcher.Dispatch(async () => await NavegacionHelper.RegresarAsync("//InicioPage"));
        return true;
    }
}