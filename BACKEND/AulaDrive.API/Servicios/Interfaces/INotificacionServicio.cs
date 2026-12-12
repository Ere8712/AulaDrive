using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface INotificacionServicio
{
    Task<RespuestaGeneral> RegistrarAsync(RegistrarNotificacionSolicitud solicitud);
    Task<RespuestaGeneral> ConsultarPorUsuarioAsync(int usuarioId);
    Task<RespuestaGeneral> ConsultarPorIdAsync(int notificacionId, int usuarioId);
    Task<RespuestaGeneral> MarcarLeidaAsync(int notificacionId, int usuarioId);
    Task<RespuestaGeneral> ConsultarPendientesAsync(int usuarioId);
}