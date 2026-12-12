using System.Security.Claims;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AulaDrive.API.Controladores;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class InscripcionesController : ControllerBase
{
    private readonly IInscripcionServicio _inscripcionServicio;

    public InscripcionesController(IInscripcionServicio inscripcionServicio)
    {
        _inscripcionServicio = inscripcionServicio;
    }

    private int ObtenerUsuarioId()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : 0;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> InscribirAlumno([FromBody] InscribirAlumnoSolicitud solicitud)
    {
        var administradorId = ObtenerUsuarioId();
        var respuesta = await _inscripcionServicio.InscribirAlumnoAsync(solicitud, administradorId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpDelete("{inscripcionId:int}")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DesinscribirAlumno(int inscripcionId)
    {
        var administradorId = ObtenerUsuarioId();
        var respuesta = await _inscripcionServicio.DesinscribirAlumnoAsync(inscripcionId, administradorId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("curso/{cursoId:int}")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarAlumnosPorCurso(int cursoId)
    {
        var respuesta = await _inscripcionServicio.ConsultarAlumnosPorCursoAsync(cursoId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }
}