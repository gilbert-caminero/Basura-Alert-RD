using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using SQLite;
using Basura_Alert_RD.Models;

namespace Basura_Alert_RD.Services;

public static class AlarmaService
{
    private const string NombreDb = "basura_alert_rd.db3";

    private static readonly Lazy<Task<SQLiteAsyncConnection>> _dbLazy = new(async () =>
    {
        string rutaDb = Path.Combine(FileSystem.AppDataDirectory, NombreDb);
        var conexion = new SQLiteAsyncConnection(rutaDb);

        await conexion.CreateTableAsync<AlarmaBasura>();
        await conexion.CreateTableAsync<PuntoReciclaje>();
        await conexion.CreateTableAsync<UsuarioPerfil>();

        await SembrarDatosInicialesAsync(conexion);
        return conexion;
    });

    public static ObservableCollection<AlarmaBasura> Alertas { get; set; } = new();
    public static ObservableCollection<PuntoReciclaje> PuntosReciclaje { get; set; } = new();
    public static UsuarioPerfil UsuarioActual { get; set; }

    public static Task<SQLiteAsyncConnection> ObtenerConexionAsync() => _dbLazy.Value;

    public static async Task InicializarAsync()
    {
        await ObtenerConexionAsync();
        await RefrescarListasAsync();
    }

    private static async Task SembrarDatosInicialesAsync(SQLiteAsyncConnection db)
    {
        int totalUsuarios = await db.Table<UsuarioPerfil>().CountAsync();
        if (totalUsuarios == 0)
        {
            await db.InsertAllAsync(new List<UsuarioPerfil>
            {
                new UsuarioPerfil { NombreUsuario = "Admin", Contrasena = "123", Rol = "Admin", Correo = "admin@basuraalert.do" },
                new UsuarioPerfil { NombreUsuario = "Vecino", Contrasena = "123", Rol = "Ciudadano", Correo = "vecino@basuraalert.do" }
            });
        }

        int totalAlertas = await db.Table<AlarmaBasura>().CountAsync();
        if (totalAlertas == 0)
        {
            await db.InsertAllAsync(new List<AlarmaBasura>
            {
                new AlarmaBasura
                {
                    Titulo = "Acumulación en vía",
                    Sector = "Palacio de Engombe",
                    Descripcion = "Residuos sólidos acumulados en la esquina principal.",
                    ReportadoPor = "Admin",
                    NivelPrioridad = "Alta",
                    FechaHora = DateTime.Now.AddHours(-2),
                    Fecha = DateTime.Now.AddHours(-2)
                },
                new AlarmaBasura
                {
                    Titulo = "Contenedor desbordado",
                    Sector = "Calle Los Pinos",
                    Descripcion = "Contenedor lleno antes del paso del camión.",
                    ReportadoPor = "Vecino",
                    NivelPrioridad = "Media",
                    FechaHora = DateTime.Now.AddHours(-1),
                    Fecha = DateTime.Now.AddHours(-1)
                }
            });
        }

        int totalPuntos = await db.Table<PuntoReciclaje>().CountAsync();
        if (totalPuntos == 0)
        {
            await db.InsertAllAsync(new List<PuntoReciclaje>
            {
                new PuntoReciclaje { NombrePunto = "Punto Engombe", Ubicacion = "Zona Universitaria", Horario = "8:00 AM - 5:00 PM", TipoMaterial = "Plástico y Cartón", CreadoPor = "Admin" },
                new PuntoReciclaje { NombrePunto = "EcoPunto Los Pinos", Ubicacion = "Calle Principal #12", Horario = "9:00 AM - 4:00 PM", TipoMaterial = "Vidrio y Metal", CreadoPor = "Vecino" }
            });
        }
    }

    public static async Task RefrescarListasAsync()
    {
        var db = await ObtenerConexionAsync();

        var alertasDb = await db.Table<AlarmaBasura>().OrderByDescending(a => a.Id).ToListAsync();
        Alertas.Clear();
        foreach (var item in alertasDb)
            Alertas.Add(item);

        var puntosDb = await db.Table<PuntoReciclaje>().OrderByDescending(p => p.Id).ToListAsync();
        PuntosReciclaje.Clear();
        foreach (var item in puntosDb)
            PuntosReciclaje.Add(item);
    }

    public static async Task<(bool Ok, string Error)> EmitirAlarmaAsync(string titulo, string sector, string usuario, string descripcion = "", string prioridad = "Media")
    {
        try
        {
            var db = await ObtenerConexionAsync();
            var nueva = new AlarmaBasura
            {
                Titulo = (titulo ?? string.Empty).Trim(),
                Sector = (sector ?? string.Empty).Trim(),
                ReportadoPor = string.IsNullOrWhiteSpace(usuario) ? "Anónimo" : usuario.Trim(),
                Descripcion = descripcion?.Trim() ?? string.Empty,
                NivelPrioridad = string.IsNullOrWhiteSpace(prioridad) ? "Media" : prioridad.Trim(),
                FechaHora = DateTime.Now,
                Fecha = DateTime.Now
            };

            await db.InsertAsync(nueva);
            Alertas.Insert(0, nueva);
            return (true, string.Empty);
        }
        catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Ya existe una alerta con ese título.");
        }
    }

    public static async Task<(bool Ok, string Error)> ActualizarAlertaAsync(AlarmaBasura alertaModificada, string nuevoTitulo, string nuevoSector, string nuevaDescripcion = "", string nuevaPrioridad = "Media")
    {
        if (alertaModificada == null)
            return (false, "Alerta no válida.");

        try
        {
            var db = await ObtenerConexionAsync();
            alertaModificada.Titulo = (nuevoTitulo ?? string.Empty).Trim();
            alertaModificada.Sector = (nuevoSector ?? string.Empty).Trim();
            alertaModificada.Descripcion = nuevaDescripcion?.Trim() ?? string.Empty;
            alertaModificada.NivelPrioridad = string.IsNullOrWhiteSpace(nuevaPrioridad) ? "Media" : nuevaPrioridad.Trim();

            await db.UpdateAsync(alertaModificada);
            await RefrescarListasAsync();
            return (true, string.Empty);
        }
        catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Ya existe otra alerta con ese título.");
        }
    }

    public static async Task<bool> EliminarAlarmaAsync(AlarmaBasura alerta)
    {
        if (alerta == null) return false;
        var db = await ObtenerConexionAsync();
        int filas = await db.DeleteAsync(alerta);
        if (filas > 0)
        {
            Alertas.Remove(alerta);
            return true;
        }
        return false;
    }

    public static async Task<(bool Ok, string Error)> AgregarPuntoReciclajeAsync(string nombre, string ubicacion, string horario, string tipoMaterial = "General", string creadoPor = "")
    {
        try
        {
            var db = await ObtenerConexionAsync();
            string autor = !string.IsNullOrWhiteSpace(creadoPor)
                ? creadoPor.Trim()
                : (UsuarioActual?.NombreUsuario ?? "Anónimo");

            var nuevo = new PuntoReciclaje
            {
                NombrePunto = (nombre ?? string.Empty).Trim(),
                Ubicacion = (ubicacion ?? string.Empty).Trim(),
                Horario = string.IsNullOrWhiteSpace(horario) ? "8:00 AM - 5:00 PM" : horario.Trim(),
                TipoMaterial = string.IsNullOrWhiteSpace(tipoMaterial) ? "General" : tipoMaterial.Trim(),
                CreadoPor = autor
            };

            await db.InsertAsync(nuevo);
            PuntosReciclaje.Insert(0, nuevo);
            return (true, string.Empty);
        }
        catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Ya existe un punto de reciclaje con ese nombre.");
        }
    }

    public static async Task<(bool Ok, string Error)> ActualizarPuntoReciclajeAsync(PuntoReciclaje puntoModificado, string nuevoNombre, string nuevaUbicacion, string nuevoHorario, string nuevoMaterial = "General")
    {
        if (puntoModificado == null)
            return (false, "Punto no válido.");

        try
        {
            var db = await ObtenerConexionAsync();
            puntoModificado.NombrePunto = (nuevoNombre ?? string.Empty).Trim();
            puntoModificado.Ubicacion = (nuevaUbicacion ?? string.Empty).Trim();
            puntoModificado.Horario = string.IsNullOrWhiteSpace(nuevoHorario) ? "8:00 AM - 5:00 PM" : nuevoHorario.Trim();
            puntoModificado.TipoMaterial = string.IsNullOrWhiteSpace(nuevoMaterial) ? "General" : nuevoMaterial.Trim();

            await db.UpdateAsync(puntoModificado);
            await RefrescarListasAsync();
            return (true, string.Empty);
        }
        catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Ya existe otro punto de reciclaje con ese nombre.");
        }
    }

    public static async Task<bool> EliminarPuntoReciclajeAsync(PuntoReciclaje punto)
    {
        if (punto == null) return false;
        var db = await ObtenerConexionAsync();
        int filas = await db.DeleteAsync(punto);
        if (filas > 0)
        {
            PuntosReciclaje.Remove(punto);
            return true;
        }
        return false;
    }

    public static async Task<(bool Ok, string Error, UsuarioPerfil Usuario)> LoginAsync(string nombreUsuario, string contrasena)
    {
        var db = await ObtenerConexionAsync();
        string usuarioBuscado = (nombreUsuario ?? string.Empty).Trim();
        string claveBuscada = contrasena ?? string.Empty;

        var usuarios = await db.Table<UsuarioPerfil>().ToListAsync();
        var usuario = usuarios.FirstOrDefault(u =>
            string.Equals(u.NombreUsuario, usuarioBuscado, StringComparison.OrdinalIgnoreCase) &&
            u.Contrasena == claveBuscada);

        if (usuario == null)
            return (false, "Usuario o contraseña incorrectos.", null);

        UsuarioActual = usuario;
        return (true, string.Empty, usuario);
    }

    public static async Task<(bool Ok, string Error, UsuarioPerfil Usuario)> RegistrarUsuarioAsync(string nombreUsuario, string contrasena, string correo = "", string rol = "Ciudadano")
    {
        try
        {
            var db = await ObtenerConexionAsync();
            var nuevoUsuario = new UsuarioPerfil
            {
                NombreUsuario = (nombreUsuario ?? string.Empty).Trim(),
                Contrasena = contrasena ?? string.Empty,
                Correo = correo?.Trim() ?? string.Empty,
                Rol = string.IsNullOrWhiteSpace(rol) ? "Ciudadano" : rol.Trim(),
                UsuariosBloqueados = string.Empty
            };

            await db.InsertAsync(nuevoUsuario);
            UsuarioActual = nuevoUsuario;
            return (true, string.Empty, nuevoUsuario);
        }
        catch (SQLiteException ex) when (ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
        {
            return (false, "Ese nombre de usuario ya está registrado.", null);
        }
    }

    public static List<string> ObtenerBloqueadosActuales()
    {
        if (UsuarioActual == null || string.IsNullOrWhiteSpace(UsuarioActual.UsuariosBloqueados))
            return new List<string>();

        return UsuarioActual.UsuariosBloqueados
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static bool EstaUsuarioBloqueado(string autor)
    {
        if (string.IsNullOrWhiteSpace(autor)) return false;
        return ObtenerBloqueadosActuales().Contains(autor.Trim(), StringComparer.OrdinalIgnoreCase);
    }

    public static async Task AlternarBloqueoUsuarioAsync(string autor)
    {
        if (UsuarioActual == null || string.IsNullOrWhiteSpace(autor)) return;

        string objetivo = autor.Trim();
        var lista = ObtenerBloqueadosActuales();

        if (lista.Contains(objetivo, StringComparer.OrdinalIgnoreCase))
            lista.RemoveAll(x => string.Equals(x?.ToString(), objetivo, StringComparison.OrdinalIgnoreCase));
        else
            lista.Add(objetivo);

        UsuarioActual.UsuariosBloqueados = string.Join(",", lista);
        var db = await ObtenerConexionAsync();
        await db.UpdateAsync(UsuarioActual);
    }
}