using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface IInscripcionServicio
{
    Task<RespuestaGeneral> InscribirAlumnoAsync(InscribirAlumnoSolicitud solicitud, int administradorId);
    Task<RespuestaGeneral> DesinscribirAlumnoAsync(int inscripcionId, int administradorId);
    Task<RespuestaGeneral> ConsultarAlumnosPorCursoAsync(int cursoId);
}