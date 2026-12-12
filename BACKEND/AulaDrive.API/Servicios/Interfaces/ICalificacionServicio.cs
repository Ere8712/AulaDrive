using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface ICalificacionServicio
{
    Task<RespuestaGeneral> RegistrarAsync(int maestroId, RegistrarCalificacionSolicitud solicitud);
    Task<RespuestaGeneral> ConsultarPorCursoAsync(int cursoId, int maestroId);
    Task<RespuestaGeneral> ConsultarPorIdAsync(int calificacionId, int maestroId);
    Task<RespuestaGeneral> ActualizarAsync(int calificacionId, int maestroId, ActualizarCalificacionSolicitud solicitud);
    Task<RespuestaGeneral> ConsultarPorAlumnoAsync(int alumnoId);
    Task<RespuestaGeneral> ConsultarHistorialPorEntregaAsync(int entregaId, int usuarioId);
    Task<RespuestaGeneral> ConsultarHistorialPorAlumnoAsync(int alumnoId);
}