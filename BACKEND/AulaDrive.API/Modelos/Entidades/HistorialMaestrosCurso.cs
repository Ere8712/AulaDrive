namespace AulaDrive.API.Modelos.Entidades;

public class HistorialMaestrosCurso
{
    public int HistorialId { get; set; }
    public int CursoId { get; set; }
    public int? MaestroAnteriorId { get; set; }
    public string? CodigoMaestroAnterior { get; set; }
    public string? NombreMaestroAnterior { get; set; }
    public int MaestroNuevoId { get; set; }
    public string? CodigoMaestroNuevo { get; set; }
    public string? NombreMaestroNuevo { get; set; }
    public DateTime FechaCambio { get; set; }
    public int? UsuarioCambioId { get; set; }
}