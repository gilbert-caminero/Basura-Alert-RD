using SQLite;

namespace Basura_Alert_RD.Models;

[Table("Usuarios")]
public class UsuarioPerfil
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string NombreUsuario { get; set; } = string.Empty;

    public string Contrasena { get; set; } = string.Empty;
    public string Rol { get; set; } = "Ciudadano";
    public string Correo { get; set; } = string.Empty;
    public string UsuariosBloqueados { get; set; } = string.Empty;

    [Ignore]
    public bool EsAdmin => Rol == "Admin";
}