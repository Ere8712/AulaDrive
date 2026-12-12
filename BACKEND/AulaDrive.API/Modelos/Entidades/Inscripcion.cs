namespace AulaDrive.API.Modelos.Entidades;

public class Inscripcion
{
    public int InscripcionId { get; set; }
    public int CursoId { get; set; }
    public string? NombreCurso { get; set; }
    public int AlumnoId { get; set; }
    public string? CodigoAlumno { get; set; }
    public string? NombreAlumno { get; set; }
    public string? ApellidoPaternoAlumno { get; set; }
    public string? ApellidoMaternoAlumno { get; set; }
    public DateTime FechaInscripcion { get; set; }
    public DateTime? FechaDesinscripcion { get; set; }
    public bool Activa { get; set; }
}