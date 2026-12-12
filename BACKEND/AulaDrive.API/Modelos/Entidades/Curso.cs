namespace AulaDrive.API.Modelos.Entidades;

public class Curso
{
    public int CursoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int MaestroResponsableId { get; set; }
    public string? CodigoMaestro { get; set; }
    public string? NombreMaestro { get; set; }
    public string? ApellidoPaternoMaestro { get; set; }
    public string? ApellidoMaternoMaestro { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}