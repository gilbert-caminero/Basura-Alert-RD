using SQLite;

namespace Basura_Alert_RD.Models;

[Table("PuntosReciclaje")]
public class PuntoReciclaje
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string NombrePunto { get; set; } = string.Empty;

    public string Ubicacion { get; set; } = string.Empty;
    public string Horario { get; set; } = string.Empty;
    public string TipoMaterial { get; set; } = "General";
    public string CreadoPor { get; set; } = "Admin";
}