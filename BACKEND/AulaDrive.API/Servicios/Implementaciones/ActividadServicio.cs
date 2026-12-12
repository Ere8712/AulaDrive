using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class ActividadServicio : IActividadServicio
{
    private readonly ActividadRepositorio _actividadRepositorio;
    private readonly InscripcionRepositorio _inscripcionRepositorio;
    private readonly CursoRepositorio _cursoRepositorio;
    private readonly INotificacionServicio _notificacionServicio;

    public ActividadServicio(
        ActividadRepositorio actividadRepositorio,
        InscripcionRepositorio inscripcionRepositorio,
        CursoRepositorio cursoRepositorio,
        INotificacionServicio notificacionServicio)
    {
        _actividadRepositorio = actividadRepositorio;
        _inscripcionRepositorio = inscripcionRepositorio;
        _cursoRepositorio = cursoRepositorio;
        _notificacionServicio = notificacionServicio;
    }

    public async Task<RespuestaGeneral> RegistrarAsync(int maestroId, RegistrarActividadSolicitud solicitud)
    {
        if (maestroId <= 0 ||
            solicitud.CursoId <= 0 ||
            string.IsNullOrWhiteSpace(solicitud.Titulo) ||
            string.IsNullOrWhiteSpace(solicitud.Instrucciones))
        {
            return RespuestaGeneral.Error("Faltan datos obligatorios para registrar la actividad.");
        }

        try
        {
            var titulo = solicitud.Titulo.Trim();
            var nuevoId = await _actividadRepositorio.RegistrarAsync(
                solicitud.CursoId,
                maestroId,
                titulo,
                solicitud.Instrucciones.Trim(),
                solicitud.FechaLimite);

            try
            {
                var curso = await _cursoRepositorio.ConsultarPorIdAsync(solicitud.CursoId);
                var nombreCurso = curso?.Nombre ?? $"Curso #{solicitud.CursoId}";
                var inscritos = await _inscripcionRepositorio.ConsultarAlumnosPorCursoAsync(solicitud.CursoId);

                foreach (var alumno in inscritos.Where(a => a.Activa))
                {
                    await _notificacionServicio.RegistrarAsync(new RegistrarNotificacionSolicitud
                    {
                        UsuarioId = alumno.AlumnoId,
                        Tipo = "NuevaActividad",
                        Titulo = "Nueva actividad publicada",
                        Mensaje = $"Se publicó \"{titulo}\" en {nombreCurso}. Fecha límite: {solicitud.FechaLimite:dd/MM/yyyy HH:mm}.",
                        ReferenciaId = nuevoId
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Notificación NuevaActividad] {ex.Message}");
            }

            return RespuestaGeneral.Ok("Actividad registrada correctamente.", new { ActividadId = nuevoId });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorCursoMaestroAsync(int cursoId, int maestroId)
    {
        if (cursoId <= 0 || maestroId <= 0)
            return RespuestaGeneral.Error("El curso y el maestro son obligatorios.");

        try
        {
            var actividades = await _actividadRepositorio.ConsultarPorCursoMaestroAsync(cursoId, maestroId);
            return RespuestaGeneral.Ok("Actividades consultadas correctamente.", actividades);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorCursoAlumnoAsync(int cursoId, int alumnoId)
    {
        if (cursoId <= 0 || alumnoId <= 0)
            return RespuestaGeneral.Error("El curso y el alumno son obligatorios.");

        try
        {
            var actividades = await _actividadRepositorio.ConsultarPorCursoAlumnoAsync(cursoId, alumnoId);
            return RespuestaGeneral.Ok("Actividades consultadas correctamente.", actividades);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorIdAsync(int actividadId, int usuarioId, string rol)
    {
        if (actividadId <= 0 || usuarioId <= 0)
            return RespuestaGeneral.Error("El identificador de actividad y usuario no son válidos.");

        try
        {
            var actividad = rol == "Maestro"
                ? await _actividadRepositorio.ConsultarPorIdMaestroAsync(actividadId, usuarioId)
                : await _actividadRepositorio.ConsultarPorIdAlumnoAsync(actividadId, usuarioId);

            if (actividad is null)
                return RespuestaGeneral.Error("Actividad no encontrada o no tienes acceso a ella.");

            return RespuestaGeneral.Ok("Actividad consultada correctamente.", actividad);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ActualizarAsync(int actividadId, int maestroId, ActualizarActividadSolicitud solicitud)
    {
        if (actividadId <= 0 ||
            maestroId <= 0 ||
            string.IsNullOrWhiteSpace(solicitud.Titulo) ||
            string.IsNullOrWhiteSpace(solicitud.Instrucciones))
        {
            return RespuestaGeneral.Error("Datos incompletos para actualizar la actividad.");
        }

        try
        {
            var mensaje = await _actividadRepositorio.ActualizarAsync(
                actividadId,
                maestroId,
                solicitud.Titulo.Trim(),
                solicitud.Instrucciones.Trim(),
                solicitud.FechaLimite);

            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> CerrarAsync(int actividadId, int maestroId)
    {
        if (actividadId <= 0 || maestroId <= 0)
            return RespuestaGeneral.Error("La actividad y el maestro son obligatorios.");

        try
        {
            var mensaje = await _actividadRepositorio.CerrarAsync(actividadId, maestroId);
            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ReabrirAsync(int actividadId, int maestroId, ReabrirActividadSolicitud solicitud)
    {
        if (actividadId <= 0 ||
            maestroId <= 0 ||
            string.IsNullOrWhiteSpace(solicitud.Titulo) ||
            string.IsNullOrWhiteSpace(solicitud.Instrucciones))
        {
            return RespuestaGeneral.Error("La actividad, título, instrucciones y nueva fecha límite son obligatorios.");
        }

        try
        {
            var mensaje = await _actividadRepositorio.ReabrirAsync(
                actividadId,
                maestroId,
                solicitud.Titulo.Trim(),
                solicitud.Instrucciones.Trim(),
                solicitud.FechaLimiteNueva);

            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}