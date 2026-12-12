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
public class EntregasController : ControllerBase
{
    private readonly IEntregaServicio _entregaServicio;

    public EntregasController(IEntregaServicio entregaServicio)
    {
        _entregaServicio = entregaServicio;
    }

    private int ObtenerUsuarioId()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : 0;
    }

    [HttpPost]
    [Authorize(Roles = "Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarEntregaSolicitud solicitud)
    {
        var alumnoId = ObtenerUsuarioId();
        var respuesta = await _entregaServicio.RegistrarAsync(alumnoId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("actividad/{actividadId:int}/maestro")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorActividadMaestro(int actividadId)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _entregaServicio.ConsultarPorActividadMaestroAsync(actividadId, maestroId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("actividad/{actividadId:int}/alumno")]
    [Authorize(Roles = "Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorActividadAlumno(int actividadId)
    {
        var alumnoId = ObtenerUsuarioId();
        var respuesta = await _entregaServicio.ConsultarPorActividadAlumnoAsync(actividadId, alumnoId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("{entregaId:int}")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorId(int entregaId)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _entregaServicio.ConsultarPorIdAsync(entregaId, maestroId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPut("{entregaId:int}")]
    [Authorize(Roles = "Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Actualizar(int entregaId, [FromBody] ActualizarEntregaSolicitud solicitud)
    {
        var alumnoId = ObtenerUsuarioId();
        var respuesta = await _entregaServicio.ActualizarAsync(entregaId, alumnoId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }
}