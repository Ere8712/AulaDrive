using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class CalificacionServicio : ICalificacionServicio
{
    private readonly CalificacionRepositorio _calificacionRepositorio;
    private readonly EntregaRepositorio _entregaRepositorio;
    private readonly INotificacionServicio _notificacionServicio;

    public CalificacionServicio(
        CalificacionRepositorio calificacionRepositorio,
        EntregaRepositorio entregaRepositorio,
        INotificacionServicio notificacionServicio)
    {
        _calificacionRepositorio = calificacionRepositorio;
        _entregaRepositorio = entregaRepositorio;
        _notificacionServicio = notificacionServicio;
    }

    public async Task<RespuestaGeneral> RegistrarAsync(int maestroId, RegistrarCalificacionSolicitud solicitud)
    {
        if (maestroId <= 0 || solicitud.EntregaId <= 0)
            return RespuestaGeneral.Error("El maestro y la entrega son obligatorios.");

        try
        {
            var nuevoId = await _calificacionRepositorio.RegistrarAsync(
                solicitud.EntregaId,
                maestroId,
                solicitud.Calificacion,
                string.IsNullOrWhiteSpace(solicitud.Observaciones) ? null : solicitud.Observaciones.Trim());

            try
            {
                var entrega = await _entregaRepositorio.ConsultarPorIdAsync(solicitud.EntregaId, maestroId);
                if (entrega is not null)
                {
                    await _notificacionServicio.RegistrarAsync(new RegistrarNotificacionSolicitud
                    {
                        UsuarioId = entrega.AlumnoId,
                        Tipo = "NuevaCalificacion",
                        Titulo = "Entrega calificada",
                        Mensaje = $"Tu entrega en \"{entrega.TituloActividad}\" obtuvo {solicitud.Calificacion}/100.",
                        ReferenciaId = nuevoId
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Notificación NuevaCalificacion] {ex.Message}");
            }

            return RespuestaGeneral.Ok("Calificación registrada correctamente.", new { CalificacionId = nuevoId });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorCursoAsync(int cursoId, int maestroId)
    {
        if (cursoId <= 0 || maestroId <= 0)
            return RespuestaGeneral.Error("El curso y el maestro son obligatorios.");

        try
        {
            var calificaciones = await _calificacionRepositorio.ConsultarPorCursoAsync(cursoId, maestroId);
            return RespuestaGeneral.Ok("Calificaciones consultadas correctamente.", calificaciones);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorIdAsync(int calificacionId, int maestroId)
    {
        if (calificacionId <= 0 || maestroId <= 0)
            return RespuestaGeneral.Error("La calificación y el maestro son obligatorios.");

        try
        {
            var calificacion = await _calificacionRepositorio.ConsultarPorIdAsync(calificacionId, maestroId);
            if (calificacion is null)
                return RespuestaGeneral.Error("Calificación no encontrada.");

            return RespuestaGeneral.Ok("Calificación consultada correctamente.", calificacion);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ActualizarAsync(int calificacionId, int maestroId, ActualizarCalificacionSolicitud solicitud)
    {
        if (calificacionId <= 0 || maestroId <= 0)
            return RespuestaGeneral.Error("La calificación y el maestro son obligatorios.");

        try
        {
            var mensaje = await _calificacionRepositorio.ActualizarAsync(
                calificacionId,
                maestroId,
                solicitud.Calificacion,
                string.IsNullOrWhiteSpace(solicitud.Observaciones) ? null : solicitud.Observaciones.Trim());

            try
            {
                var calificacion = await _calificacionRepositorio.ConsultarPorIdAsync(calificacionId, maestroId);
                if (calificacion?.AlumnoId is not null)
                {
                    await _notificacionServicio.RegistrarAsync(new RegistrarNotificacionSolicitud
                    {
                        UsuarioId = calificacion.AlumnoId.Value,
                        Tipo = "NuevaCalificacion",
                        Titulo = "Calificación actualizada",
                        Mensaje = $"Tu calificación en \"{calificacion.TituloActividad}\" se actualizó a {solicitud.Calificacion}/100.",
                        ReferenciaId = calificacionId
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Notificación NuevaCalificacion] {ex.Message}");
            }

            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorAlumnoAsync(int alumnoId)
    {
        if (alumnoId <= 0)
            return RespuestaGeneral.Error("El identificador del alumno no es válido.");

        try
        {
            var calificaciones = await _calificacionRepositorio.ConsultarPorAlumnoAsync(alumnoId);
            return RespuestaGeneral.Ok("Calificaciones del alumno consultadas correctamente.", calificaciones);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarHistorialPorEntregaAsync(int entregaId, int usuarioId)
    {
        if (entregaId <= 0 || usuarioId <= 0)
            return RespuestaGeneral.Error("La entrega y el usuario son obligatorios.");

        try
        {
            var historial = await _calificacionRepositorio.ConsultarHistorialPorEntregaAsync(entregaId, usuarioId);
            return RespuestaGeneral.Ok("Historial de calificaciones consultado correctamente.", historial);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarHistorialPorAlumnoAsync(int alumnoId)
    {
        if (alumnoId <= 0)
            return RespuestaGeneral.Error("El identificador del alumno no es válido.");

        try
        {
            var historial = await _calificacionRepositorio.ConsultarHistorialPorAlumnoAsync(alumnoId);
            return RespuestaGeneral.Ok("Historial de calificaciones del alumno consultado correctamente.", historial);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}