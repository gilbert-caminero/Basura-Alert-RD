using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace Basura_Alert_RD.Services;

public static class NavegacionHelper
{
    public static async Task RegresarAsync(string rutaRespaldo = "//AlertasPage")
    {
        try
        {
            if (Shell.Current?.Navigation != null && Shell.Current.Navigation.NavigationStack.Count > 1)
            {
                await Shell.Current.GoToAsync("..");
                return;
            }

            if (Shell.Current?.Navigation != null && Shell.Current.Navigation.ModalStack.Count > 0)
            {
                await Shell.Current.Navigation.PopModalAsync();
                return;
            }

            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync(rutaRespaldo);
            }
        }
        catch
        {
            try
            {
                if (Shell.Current != null)
                    await Shell.Current.GoToAsync("//InicioPage");
            }
            catch
            {
                // Evita caída no controlada si la navegación está en transición
            }
        }
    }
}