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
public class ActividadesController : ControllerBase
{
    private readonly IActividadServicio _actividadServicio;

    public ActividadesController(IActividadServicio actividadServicio)
    {
        _actividadServicio = actividadServicio;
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
    public async Task<IActionResult> Registrar([FromBody] RegistrarActividadSolicitud solicitud)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _actividadServicio.RegistrarAsync(maestroId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("curso/{cursoId:int}/maestro")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorCursoMaestro(int cursoId)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _actividadServicio.ConsultarPorCursoMaestroAsync(cursoId, maestroId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("curso/{cursoId:int}/alumno")]
    [Authorize(Roles = "Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorCursoAlumno(int cursoId)
    {
        var alumnoId = ObtenerUsuarioId();
        var respuesta = await _actividadServicio.ConsultarPorCursoAlumnoAsync(cursoId, alumnoId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("{actividadId:int}")]
    [Authorize(Roles = "Maestro,Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorId(int actividadId)
    {
        var usuarioId = ObtenerUsuarioId();
        var rol = ObtenerRol();
        var respuesta = await _actividadServicio.ConsultarPorIdAsync(actividadId, usuarioId, rol);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPut("{actividadId:int}")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Actualizar(int actividadId, [FromBody] ActualizarActividadSolicitud solicitud)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _actividadServicio.ActualizarAsync(actividadId, maestroId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPatch("{actividadId:int}/cerrar")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Cerrar(int actividadId)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _actividadServicio.CerrarAsync(actividadId, maestroId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPatch("{actividadId:int}/reabrir")]
    [Authorize(Roles = "Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Reabrir(int actividadId, [FromBody] ReabrirActividadSolicitud solicitud)
    {
        var maestroId = ObtenerUsuarioId();
        var respuesta = await _actividadServicio.ReabrirAsync(actividadId, maestroId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }
}