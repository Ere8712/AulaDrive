using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class InscripcionServicio : IInscripcionServicio
{
    private readonly InscripcionRepositorio _inscripcionRepositorio;

    public InscripcionServicio(InscripcionRepositorio inscripcionRepositorio)
    {
        _inscripcionRepositorio = inscripcionRepositorio;
    }

    public async Task<RespuestaGeneral> InscribirAlumnoAsync(InscribirAlumnoSolicitud solicitud, int administradorId)
    {
        if (solicitud.CursoId <= 0 || solicitud.AlumnoId <= 0)
            return RespuestaGeneral.Error("El curso y el alumno son obligatorios para inscribir.");

        try
        {
            var nuevoId = await _inscripcionRepositorio.InscribirAlumnoAsync(
                solicitud.CursoId,
                solicitud.AlumnoId,
                administradorId);

            return RespuestaGeneral.Ok("Alumno inscrito correctamente.", new { InscripcionId = nuevoId });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> DesinscribirAlumnoAsync(int inscripcionId, int administradorId)
    {
        if (inscripcionId <= 0)
            return RespuestaGeneral.Error("El identificador de inscripción no es válido.");

        try
        {
            var mensaje = await _inscripcionRepositorio.DesinscribirAlumnoAsync(inscripcionId, administradorId);
            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarAlumnosPorCursoAsync(int cursoId)
    {
        if (cursoId <= 0)
            return RespuestaGeneral.Error("El identificador del curso no es válido.");

        try
        {
            var alumnos = await _inscripcionRepositorio.ConsultarAlumnosPorCursoAsync(cursoId);
            return RespuestaGeneral.Ok("Alumnos del curso consultados correctamente.", alumnos);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}