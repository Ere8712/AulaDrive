using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface IUsuarioServicio
{
    Task<RespuestaGeneral> ConsultarRolesAsync();
    Task<RespuestaGeneral> RegistrarAsync(RegistrarUsuarioSolicitud solicitud);
    Task<RespuestaGeneral> ConsultarTodosAsync(string? rolNombre = null, bool? soloActivos = null);
    Task<RespuestaGeneral> ConsultarPorIdAsync(int usuarioId);
    Task<RespuestaGeneral> ConsultarPorCodigoAsync(string codigoUsuario);
    Task<RespuestaGeneral> ActualizarAsync(int usuarioId, ActualizarUsuarioSolicitud solicitud);
    Task<RespuestaGeneral> CambiarEstadoAsync(int usuarioId, bool activo);
}