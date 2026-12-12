namespace AulaDrive.API.Modelos.Entidades;

public class HistorialCalificaciones
{
    public int HistorialCalificacionId { get; set; }
    public int CalificacionId { get; set; }
    public int? EntregaId { get; set; }
    public int? ActividadId { get; set; }
    public string? TituloActividad { get; set; }
    public int? CursoId { get; set; }
    public string? NombreCurso { get; set; }
    public int? AlumnoId { get; set; }
    public int CalificacionAnterior { get; set; }
    public int CalificacionNueva { get; set; }
    public string? ObservacionesAnteriores { get; set; }
    public string? ObservacionesNuevas { get; set; }
    public int UsuarioModificacionId { get; set; }
    public string? CodigoUsuarioModificacion { get; set; }
    public string? NombreUsuarioModificacion { get; set; }
    public DateTime FechaModificacion { get; set; }
}