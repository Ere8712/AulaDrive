namespace AulaDrive.API.Modelos.Solicitudes;

public class RegistrarCursoSolicitud
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int MaestroResponsableId { get; set; }
}

public class ActualizarCursoSolicitud
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
}

public class CambiarMaestroCursoSolicitud
{
    public int NuevoMaestroId { get; set; }
    public int? UsuarioCambioId { get; set; }
}