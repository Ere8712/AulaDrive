using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface IEntregaServicio
{
    Task<RespuestaGeneral> RegistrarAsync(int alumnoId, RegistrarEntregaSolicitud solicitud);
    Task<RespuestaGeneral> ConsultarPorActividadMaestroAsync(int actividadId, int maestroId);
    Task<RespuestaGeneral> ConsultarPorActividadAlumnoAsync(int actividadId, int alumnoId);
    Task<RespuestaGeneral> ConsultarPorIdAsync(int entregaId, int maestroId);
    Task<RespuestaGeneral> ActualizarAsync(int entregaId, int alumnoId, ActualizarEntregaSolicitud solicitud);
}