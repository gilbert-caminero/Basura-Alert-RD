using System;
using SQLite;

namespace Basura_Alert_RD.Models;

[Table("Alertas")]
public class AlarmaBasura
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string Titulo { get; set; } = string.Empty;

    public string Sector { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string ReportadoPor { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; } = DateTime.Now;
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string NivelPrioridad { get; set; } = "Media";

    [Ignore]
    public string ResumenCorto => $"{Titulo} ({Sector}) - {NivelPrioridad}";
}