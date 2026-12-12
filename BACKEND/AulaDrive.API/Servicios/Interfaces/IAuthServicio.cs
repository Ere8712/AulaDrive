using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;

namespace AulaDrive.API.Servicios.Interfaces;

public interface IAuthServicio
{
    Task<RespuestaGeneral> LoginAsync(LoginSolicitud solicitud);
}