using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface ICursoServicio
{
    Task<RespuestaGeneral> RegistrarAsync(RegistrarCursoSolicitud solicitud, int administradorId);
    Task<RespuestaGeneral> ConsultarTodosAsync(int usuarioId, string rol, bool? soloActivos = null);
    Task<RespuestaGeneral> ConsultarPorIdAsync(int cursoId, int usuarioId, string rol);
    Task<RespuestaGeneral> ConsultarPorMaestroAsync(int maestroId, int usuarioActualId, string rol, bool? soloActivos = null);
    Task<RespuestaGeneral> ConsultarPorAlumnoAsync(int alumnoId, int usuarioActualId, string rol, bool? soloActivos = null);
    Task<RespuestaGeneral> ActualizarAsync(int cursoId, ActualizarCursoSolicitud solicitud, int administradorId);
    Task<RespuestaGeneral> DesactivarAsync(int cursoId, int administradorId);
    Task<RespuestaGeneral> CambiarMaestroAsync(int cursoId, CambiarMaestroCursoSolicitud solicitud, int administradorId);
    Task<RespuestaGeneral> ConsultarHistorialMaestrosAsync(int cursoId, int usuarioId, string rol);
}