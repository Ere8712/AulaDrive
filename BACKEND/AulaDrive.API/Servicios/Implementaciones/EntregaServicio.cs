using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class EntregaServicio : IEntregaServicio
{
    private readonly EntregaRepositorio _entregaRepositorio;
    private readonly ActividadRepositorio _actividadRepositorio;
    private readonly CursoRepositorio _cursoRepositorio;
    private readonly UsuarioRepositorio _usuarioRepositorio;
    private readonly INotificacionServicio _notificacionServicio;

    public EntregaServicio(
        EntregaRepositorio entregaRepositorio,
        ActividadRepositorio actividadRepositorio,
        CursoRepositorio cursoRepositorio,
        UsuarioRepositorio usuarioRepositorio,
        INotificacionServicio notificacionServicio)
    {
        _entregaRepositorio = entregaRepositorio;
        _actividadRepositorio = actividadRepositorio;
        _cursoRepositorio = cursoRepositorio;
        _usuarioRepositorio = usuarioRepositorio;
        _notificacionServicio = notificacionServicio;
    }

    public async Task<RespuestaGeneral> RegistrarAsync(int alumnoId, RegistrarEntregaSolicitud solicitud)
    {
        if (alumnoId <= 0 ||
            solicitud.ActividadId <= 0 ||
            (string.IsNullOrWhiteSpace(solicitud.TextoEntrega) && string.IsNullOrWhiteSpace(solicitud.EnlaceDrive)))
        {
            return RespuestaGeneral.Error("Debes indicar la actividad y proporcionar texto o enlace de Drive.");
        }

        try
        {
            var nuevoId = await _entregaRepositorio.RegistrarAsync(
                solicitud.ActividadId,
                alumnoId,
                string.IsNullOrWhiteSpace(solicitud.TextoEntrega) ? null : solicitud.TextoEntrega.Trim(),
                string.IsNullOrWhiteSpace(solicitud.EnlaceDrive) ? null : solicitud.EnlaceDrive.Trim());

            try
            {
                var actividad = await _actividadRepositorio.ConsultarPorIdAlumnoAsync(solicitud.ActividadId, alumnoId);
                if (actividad is not null)
                {
                    var curso = await _cursoRepositorio.ConsultarPorIdAsync(actividad.CursoId);
                    var alumno = await _usuarioRepositorio.ConsultarPorIdAsync(alumnoId);
                    var nombreAlumno = alumno is not null
                        ? $"{alumno.Nombre} {alumno.ApellidoPaterno}"
                        : $"Alumno #{alumnoId}";

                    if (curso is not null)
                    {
                        await _notificacionServicio.RegistrarAsync(new RegistrarNotificacionSolicitud
                        {
                            UsuarioId = curso.MaestroResponsableId,
                            Tipo = "NuevaEntrega",
                            Titulo = "Nueva entrega recibida",
                            Mensaje = $"{nombreAlumno} envió una entrega en \"{actividad.Titulo}\".",
                            ReferenciaId = nuevoId
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Notificación NuevaEntrega] {ex.Message}");
            }

            return RespuestaGeneral.Ok("Entrega registrada correctamente.", new { EntregaId = nuevoId });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorActividadMaestroAsync(int actividadId, int maestroId)
    {
        if (actividadId <= 0 || maestroId <= 0)
            return RespuestaGeneral.Error("La actividad y el maestro son obligatorios.");

        try
        {
            var entregas = await _entregaRepositorio.ConsultarPorActividadMaestroAsync(actividadId, maestroId);
            return RespuestaGeneral.Ok("Entregas consultadas correctamente.", entregas);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorActividadAlumnoAsync(int actividadId, int alumnoId)
    {
        if (actividadId <= 0 || alumnoId <= 0)
            return RespuestaGeneral.Error("La actividad y el alumno son obligatorios.");

        try
        {
            var entregas = await _entregaRepositorio.ConsultarPorActividadAlumnoAsync(actividadId, alumnoId);
            return RespuestaGeneral.Ok("Entregas consultadas correctamente.", entregas);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorIdAsync(int entregaId, int maestroId)
    {
        if (entregaId <= 0 || maestroId <= 0)
            return RespuestaGeneral.Error("La entrega y el maestro son obligatorios.");

        try
        {
            var entrega = await _entregaRepositorio.ConsultarPorIdAsync(entregaId, maestroId);
            if (entrega is null)
                return RespuestaGeneral.Error("Entrega no encontrada.");

            return RespuestaGeneral.Ok("Entrega consultada correctamente.", entrega);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ActualizarAsync(int entregaId, int alumnoId, ActualizarEntregaSolicitud solicitud)
    {
        if (entregaId <= 0 ||
            alumnoId <= 0 ||
            (string.IsNullOrWhiteSpace(solicitud.TextoEntrega) && string.IsNullOrWhiteSpace(solicitud.EnlaceDrive)))
        {
            return RespuestaGeneral.Error("Debes proporcionar texto o enlace de Drive para actualizar la entrega.");
        }

        try
        {
            var mensaje = await _entregaRepositorio.ActualizarAsync(
                entregaId,
                alumnoId,
                string.IsNullOrWhiteSpace(solicitud.TextoEntrega) ? null : solicitud.TextoEntrega.Trim(),
                string.IsNullOrWhiteSpace(solicitud.EnlaceDrive) ? null : solicitud.EnlaceDrive.Trim());

            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}