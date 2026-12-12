namespace AulaDrive.API.Modelos.Solicitudes;

public class RegistrarEntregaSolicitud
{
    public int ActividadId { get; set; }
    public string? TextoEntrega { get; set; }
    public string? EnlaceDrive { get; set; }
}

public class ActualizarEntregaSolicitud
{
    public string? TextoEntrega { get; set; }
    public string? EnlaceDrive { get; set; }
}

public class RegistrarCalificacionSolicitud
{
    public int EntregaId { get; set; }
    public int Calificacion { get; set; }
    public string? Observaciones { get; set; }
}

public class ActualizarCalificacionSolicitud
{
    public int Calificacion { get; set; }
    public string? Observaciones { get; set; }
}

public class RegistrarNotificacionSolicitud
{
    public int UsuarioId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public int? ReferenciaId { get; set; }
}