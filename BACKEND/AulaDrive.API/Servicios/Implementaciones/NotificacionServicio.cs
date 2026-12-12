using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using AulaDrive.API.Servicios.TiempoReal;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class NotificacionServicio : INotificacionServicio
{
    private readonly NotificacionRepositorio _notificacionRepositorio;
    private readonly NotificacionWebSocket _notificacionWebSocket;

    public NotificacionServicio(
        NotificacionRepositorio notificacionRepositorio,
        NotificacionWebSocket notificacionWebSocket)
    {
        _notificacionRepositorio = notificacionRepositorio;
        _notificacionWebSocket = notificacionWebSocket;
    }

    public async Task<RespuestaGeneral> RegistrarAsync(RegistrarNotificacionSolicitud solicitud)
    {
        if (solicitud.UsuarioId <= 0 ||
            string.IsNullOrWhiteSpace(solicitud.Tipo) ||
            string.IsNullOrWhiteSpace(solicitud.Titulo) ||
            string.IsNullOrWhiteSpace(solicitud.Mensaje))
        {
            return RespuestaGeneral.Error("Faltan campos obligatorios para registrar la notificación.");
        }

        try
        {
            var tipo = solicitud.Tipo.Trim();
            var titulo = solicitud.Titulo.Trim();
            var mensaje = solicitud.Mensaje.Trim();

            var nuevoId = await _notificacionRepositorio.RegistrarAsync(
                solicitud.UsuarioId,
                tipo,
                titulo,
                mensaje,
                solicitud.ReferenciaId);

            // Empujar en tiempo real al usuario si tiene sesión WebSocket abierta
            await _notificacionWebSocket.EnviarAUsuarioAsync(solicitud.UsuarioId, new
            {
                NotificacionId = nuevoId,
                UsuarioId = solicitud.UsuarioId,
                Tipo = tipo,
                Titulo = titulo,
                Mensaje = mensaje,
                ReferenciaId = solicitud.ReferenciaId,
                Leida = false,
                FechaCreacion = DateTime.Now
            });

            return RespuestaGeneral.Ok("Notificación registrada correctamente.", new { NotificacionId = nuevoId });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorUsuarioAsync(int usuarioId)
    {
        if (usuarioId <= 0)
            return RespuestaGeneral.Error("El identificador de usuario no es válido.");

        try
        {
            var notificaciones = await _notificacionRepositorio.ConsultarPorUsuarioAsync(usuarioId);
            return RespuestaGeneral.Ok("Notificaciones consultadas correctamente.", notificaciones);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorIdAsync(int notificacionId, int usuarioId)
    {
        if (notificacionId <= 0 || usuarioId <= 0)
            return RespuestaGeneral.Error("La notificación y el usuario son obligatorios.");

        try
        {
            var notificacion = await _notificacionRepositorio.ConsultarPorIdAsync(notificacionId, usuarioId);
            if (notificacion is null)
                return RespuestaGeneral.Error("Notificación no encontrada.");

            return RespuestaGeneral.Ok("Notificación consultada correctamente.", notificacion);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> MarcarLeidaAsync(int notificacionId, int usuarioId)
    {
        if (notificacionId <= 0 || usuarioId <= 0)
            return RespuestaGeneral.Error("La notificación y el usuario son obligatorios.");

        try
        {
            var mensaje = await _notificacionRepositorio.MarcarLeidaAsync(notificacionId, usuarioId);
            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPendientesAsync(int usuarioId)
    {
        if (usuarioId <= 0)
            return RespuestaGeneral.Error("El identificador de usuario no es válido.");

        try
        {
            var (pendientes, total) = await _notificacionRepositorio.ConsultarPendientesAsync(usuarioId);
            return RespuestaGeneral.Ok("Notificaciones pendientes consultadas correctamente.", new
            {
                TotalPendientes = total,
                Notificaciones = pendientes
            });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}