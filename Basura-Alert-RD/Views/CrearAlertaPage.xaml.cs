using Microsoft.Maui.Controls;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.Views;

public partial class CrearAlertaPage : ContentPage
{
    public CrearAlertaPage()
    {
        InitializeComponent();
    }

    protected override bool OnBackButtonPressed()
    {
        Dispatcher.Dispatch(async () => await NavegacionHelper.RegresarAsync());
        return true;
    }
}