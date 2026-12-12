namespace AulaDrive.API.Modelos.Entidades;

public class Actividad
{
    public int ActividadId { get; set; }
    public int CursoId { get; set; }
    public string? NombreCurso { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Instrucciones { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; }
    public DateTime FechaLimite { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? EstadoEfectivo { get; set; }
    public string? EstadoBD { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}