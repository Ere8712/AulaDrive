using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface IActividadServicio
{
    Task<RespuestaGeneral> RegistrarAsync(int maestroId, RegistrarActividadSolicitud solicitud);
    Task<RespuestaGeneral> ConsultarPorCursoMaestroAsync(int cursoId, int maestroId);
    Task<RespuestaGeneral> ConsultarPorCursoAlumnoAsync(int cursoId, int alumnoId);
    Task<RespuestaGeneral> ConsultarPorIdAsync(int actividadId, int usuarioId, string rol);
    Task<RespuestaGeneral> ActualizarAsync(int actividadId, int maestroId, ActualizarActividadSolicitud solicitud);
    Task<RespuestaGeneral> CerrarAsync(int actividadId, int maestroId);
    Task<RespuestaGeneral> ReabrirAsync(int actividadId, int maestroId, ReabrirActividadSolicitud solicitud);
}