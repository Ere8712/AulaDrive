using System.Security.Claims;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AulaDrive.API.Controladores;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CalificacionesController : ControllerBase
{
    private readonly ICalificacionServicio _calificacionServicio;

    public CalificacionesController(ICalificacionServicio calificacionServicio)
    {
        _calificacionServicio = calificacionServicio;
    }

    private int ObtenerUsuarioId()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : 0;
    }

    private string ObtenerRol()
    {
        return User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
    }

    [HttpPost]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarCalificacionSolicitud solicitud)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _calificacionServicio.RegistrarAsync(maestroId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("curso/{cursoId:int}")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorCurso(int cursoId)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _calificacionServicio.ConsultarPorCursoAsync(cursoId, maestroId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("{calificacionId:int}")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorId(int calificacionId)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _calificacionServicio.ConsultarPorIdAsync(calificacionId, maestroId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPut("{calificacionId:int}")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Actualizar(int calificacionId, [FromBody] ActualizarCalificacionSolicitud solicitud)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _calificacionServicio.ActualizarAsync(calificacionId, maestroId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("alumno/{alumnoId:int}")]
    [Authorize(Roles = "Alumno,Maestro,Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorAlumno(int alumnoId)
    {
        if (ObtenerRol() == "Alumno" && ObtenerUsuarioId() != alumnoId)
            return StatusCode(StatusCodes.Status403Forbidden, RespuestaGeneral.Error("No puedes consultar las calificaciones de otro alumno."));

        var respuesta = await _calificacionServicio.ConsultarPorAlumnoAsync(alumnoId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("entrega/{entregaId:int}/historial")]
    [Authorize(Roles = "Maestro,Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarHistorialPorEntrega(int entregaId)
    {
        var usuarioId = ObtenerUsuarioId();
        var respuesta = await _calificacionServicio.ConsultarHistorialPorEntregaAsync(entregaId, usuarioId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("alumno/{alumnoId:int}/historial")]
    [Authorize(Roles = "Alumno,Maestro,Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarHistorialPorAlumno(int alumnoId)
    {
        if (ObtenerRol() == "Alumno" && ObtenerUsuarioId() != alumnoId)
            return StatusCode(StatusCodes.Status403Forbidden, RespuestaGeneral.Error("No puedes consultar el historial de otro alumno."));

        var respuesta = await _calificacionServicio.ConsultarHistorialPorAlumnoAsync(alumnoId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }
}