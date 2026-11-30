using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Basura_Alert_RD.Services;

namespace Basura_Alert_RD.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    [ObservableProperty]
    private bool esModoRegistro;

    [ObservableProperty]
    private string textoBotonPrincipal = "Iniciar Sesión";

    [ObservableProperty]
    private string textoAlternarModo = "Crear usuario";

    [ObservableProperty]
    private string usuario = string.Empty;

    [ObservableProperty]
    private string contrasena = string.Empty;

    [ObservableProperty]
    private string correo = string.Empty;

    [ObservableProperty]
    private string rol = "Ciudadano";

    [ObservableProperty]
    private string usuarioError = string.Empty;

    [ObservableProperty]
    private string contrasenaError = string.Empty;

    [ObservableProperty]
    private string mensajeError = string.Empty;

    public bool TieneErrorUsuario => !string.IsNullOrWhiteSpace(UsuarioError);
    public bool TieneErrorContrasena => !string.IsNullOrWhiteSpace(ContrasenaError);
    public bool TieneMensajeError => !string.IsNullOrWhiteSpace(MensajeError);

    partial void OnEsModoRegistroChanged(bool value)
    {
        TextoBotonPrincipal = value ? "Registrar Usuario" : "Iniciar Sesión";
        TextoAlternarModo = value ? "Volver a Iniciar Sesión" : "Crear usuario";
    }

    partial void OnUsuarioErrorChanged(string value) => OnPropertyChanged(nameof(TieneErrorUsuario));
    partial void OnContrasenaErrorChanged(string value) => OnPropertyChanged(nameof(TieneErrorContrasena));
    partial void OnMensajeErrorChanged(string value) => OnPropertyChanged(nameof(TieneMensajeError));

    [RelayCommand]
    private void AlternarModo()
    {
        EsModoRegistro = !EsModoRegistro;
        LimpiarErrores();
    }

    [RelayCommand]
    private async Task ConfirmarAccionAsync()
    {
        LimpiarErrores();

        if (string.IsNullOrWhiteSpace(Usuario))
            UsuarioError = "El usuario es obligatorio.";

        if (string.IsNullOrWhiteSpace(Contrasena))
            ContrasenaError = "La contraseña es obligatoria.";

        if (TieneErrorUsuario || TieneErrorContrasena)
            return;

        try
        {
            await AlarmaService.InicializarAsync();

            if (EsModoRegistro)
            {
                var resultadoRegistro = await AlarmaService.RegistrarUsuarioAsync(Usuario, Contrasena, Correo, Rol);
                if (!resultadoRegistro.Ok)
                {
                    MensajeError = resultadoRegistro.Error;
                    return;
                }

                if (Application.Current?.Windows.Count > 0 && Application.Current.Windows[0].Page != null)
                {
                    await Application.Current.Windows[0].Page.DisplayAlert(
                        "Registro exitoso",
                        $"Usuario '{resultadoRegistro.Usuario.NombreUsuario}' creado.",
                        "OK");
                }
            }
            else
            {
                var resultadoLogin = await AlarmaService.LoginAsync(Usuario, Contrasena);
                if (!resultadoLogin.Ok)
                {
                    MensajeError = resultadoLogin.Error;
                    return;
                }
            }

            Preferences.Set("UsuarioActual", Usuario.Trim());

            Usuario = string.Empty;
            Contrasena = string.Empty;
            Correo = string.Empty;

            if (Shell.Current != null)
            {
                try
                {
                    await Shell.Current.GoToAsync("//InicioPage");
                }
                catch
                {
                    await Shell.Current.GoToAsync("..");
                }
            }
        }
        catch (Exception ex)
        {
            MensajeError = $"Error al iniciar sesión: {ex.Message}";
        }
    }

    private void LimpiarErrores()
    {
        UsuarioError = string.Empty;
        ContrasenaError = string.Empty;
        MensajeError = string.Empty;
    }
}