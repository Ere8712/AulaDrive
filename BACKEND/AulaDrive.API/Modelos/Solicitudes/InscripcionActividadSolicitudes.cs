namespace AulaDrive.API.Modelos.Solicitudes;

public class InscribirAlumnoSolicitud
{
    public int CursoId { get; set; }
    public int AlumnoId { get; set; }
}

public class DesinscribirAlumnoSolicitud
{
    public int InscripcionId { get; set; }
}

public class RegistrarActividadSolicitud
{
    public int CursoId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Instrucciones { get; set; } = string.Empty;
    public DateTime FechaLimite { get; set; }
}

public class ActualizarActividadSolicitud
{
    public string Titulo { get; set; } = string.Empty;
    public string Instrucciones { get; set; } = string.Empty;
    public DateTime FechaLimite { get; set; }
}

public class ReabrirActividadSolicitud
{
    public string Titulo { get; set; } = string.Empty;
    public string Instrucciones { get; set; } = string.Empty;
    public DateTime FechaLimiteNueva { get; set; }
}