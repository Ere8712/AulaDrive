using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class CursoServicio : ICursoServicio
{
    private readonly CursoRepositorio _cursoRepositorio;

    public CursoServicio(CursoRepositorio cursoRepositorio)
    {
        _cursoRepositorio = cursoRepositorio;
    }

    public async Task<RespuestaGeneral> RegistrarAsync(RegistrarCursoSolicitud solicitud, int administradorId)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Nombre))
            return RespuestaGeneral.Error("El nombre del curso es obligatorio.");

        if (solicitud.MaestroResponsableId <= 0)
            return RespuestaGeneral.Error("Debe seleccionar un maestro responsable válido.");

        try
        {
            var cursoId = await _cursoRepositorio.RegistrarAsync(
                solicitud.Nombre.Trim(),
                solicitud.Descripcion?.Trim(),
                solicitud.MaestroResponsableId,
                administradorId
            );

            return RespuestaGeneral.Ok("Curso registrado correctamente.", new { cursoId });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarTodosAsync(int usuarioId, string rol, bool? soloActivos = null)
    {
        try
        {
            if (rol == "Administrador")
            {
                var cursos = await _cursoRepositorio.ConsultarTodosAsync(soloActivos);
                return RespuestaGeneral.Ok("Cursos consultados correctamente.", cursos);
            }

            if (rol == "Maestro")
            {
                var cursos = await _cursoRepositorio.ConsultarPorMaestroAsync(usuarioId, soloActivos);
                return RespuestaGeneral.Ok("Cursos asignados consultados correctamente.", cursos);
            }

            if (rol == "Alumno")
            {
                var cursos = await _cursoRepositorio.ConsultarPorAlumnoAsync(usuarioId, soloActivos);
                return RespuestaGeneral.Ok("Cursos inscritos consultados correctamente.", cursos);
            }

            return RespuestaGeneral.Error("Rol no autorizado.", "FORBIDDEN");
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorIdAsync(int cursoId, int usuarioId, string rol)
    {
        try
        {
            var curso = await _cursoRepositorio.ConsultarPorIdAsync(cursoId);
            if (curso is null)
                return RespuestaGeneral.Error("El curso no existe.", "NOT_FOUND");

            if (rol == "Administrador")
                return RespuestaGeneral.Ok("Curso consultado correctamente.", curso);

            if (rol == "Maestro")
            {
                if (curso.MaestroResponsableId != usuarioId)
                    return RespuestaGeneral.Error("No tienes permiso para consultar este curso.", "FORBIDDEN");

                return RespuestaGeneral.Ok("Curso consultado correctamente.", curso);
            }

            if (rol == "Alumno")
            {
                var cursosAlumno = await _cursoRepositorio.ConsultarPorAlumnoAsync(usuarioId, null);
                if (!cursosAlumno.Any(c => c.CursoId == cursoId))
                    return RespuestaGeneral.Error("No estás inscrito en este curso.", "FORBIDDEN");

                return RespuestaGeneral.Ok("Curso consultado correctamente.", curso);
            }

            return RespuestaGeneral.Error("Rol no autorizado.", "FORBIDDEN");
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorMaestroAsync(int maestroId, int usuarioActualId, string rol, bool? soloActivos = null)
    {
        if (rol == "Maestro" && maestroId != usuarioActualId)
            return RespuestaGeneral.Error("No puedes consultar los cursos de otro maestro.", "FORBIDDEN");

        try
        {
            var cursos = await _cursoRepositorio.ConsultarPorMaestroAsync(maestroId, soloActivos);
            return RespuestaGeneral.Ok("Cursos del maestro consultados correctamente.", cursos);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorAlumnoAsync(int alumnoId, int usuarioActualId, string rol, bool? soloActivos = null)
    {
        if (rol == "Alumno" && alumnoId != usuarioActualId)
            return RespuestaGeneral.Error("No puedes consultar los cursos de otro alumno.", "FORBIDDEN");

        try
        {
            var cursos = await _cursoRepositorio.ConsultarPorAlumnoAsync(alumnoId, soloActivos);
            return RespuestaGeneral.Ok("Cursos del alumno consultados correctamente.", cursos);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ActualizarAsync(int cursoId, ActualizarCursoSolicitud solicitud, int administradorId)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Nombre))
            return RespuestaGeneral.Error("El nombre del curso es obligatorio.");

        try
        {
            var mensaje = await _cursoRepositorio.ActualizarAsync(
                cursoId,
                solicitud.Nombre.Trim(),
                solicitud.Descripcion?.Trim(),
                administradorId
            );

            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> DesactivarAsync(int cursoId, int administradorId)
    {
        try
        {
            var mensaje = await _cursoRepositorio.DesactivarAsync(cursoId, administradorId);
            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> CambiarMaestroAsync(int cursoId, CambiarMaestroCursoSolicitud solicitud, int administradorId)
    {
        if (solicitud.NuevoMaestroId <= 0)
            return RespuestaGeneral.Error("Debe indicar el identificador del nuevo maestro.");

        try
        {
            var mensaje = await _cursoRepositorio.CambiarMaestroAsync(
                cursoId,
                solicitud.NuevoMaestroId,
                administradorId
            );

            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarHistorialMaestrosAsync(int cursoId, int usuarioId, string rol)
    {
        try
        {
            if (rol == "Maestro")
            {
                var curso = await _cursoRepositorio.ConsultarPorIdAsync(cursoId);
                if (curso is null)
                    return RespuestaGeneral.Error("El curso no existe.", "NOT_FOUND");

                if (curso.MaestroResponsableId != usuarioId)
                    return RespuestaGeneral.Error("No tienes permiso para consultar el historial de este curso.", "FORBIDDEN");
            }

            var historial = await _cursoRepositorio.ConsultarHistorialMaestrosAsync(cursoId);
            return RespuestaGeneral.Ok("Historial de maestros consultado correctamente.", historial);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}