namespace AulaDrive.API.Modelos.Entidades;

public class Entrega
{
    public int EntregaId { get; set; }
    public int ActividadId { get; set; }
    public string? TituloActividad { get; set; }
    public int? CursoId { get; set; }
    public string? NombreCurso { get; set; }
    public int AlumnoId { get; set; }
    public string? CodigoAlumno { get; set; }
    public string? NombreAlumno { get; set; }
    public string? ApellidoPaternoAlumno { get; set; }
    public string? ApellidoMaternoAlumno { get; set; }
    public string? TextoEntrega { get; set; }
    public string? EnlaceDrive { get; set; }
    public DateTime FechaEntrega { get; set; }
    public bool EsTardia { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public int? Calificacion { get; set; }
    public string? Observaciones { get; set; }
    public DateTime? FechaCalificacion { get; set; }
}