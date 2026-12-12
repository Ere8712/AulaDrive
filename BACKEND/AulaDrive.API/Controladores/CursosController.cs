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
public class CursosController : ControllerBase
{
    private readonly ICursoServicio _cursoServicio;

    public CursosController(ICursoServicio cursoServicio)
    {
        _cursoServicio = cursoServicio;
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

    private IActionResult Responder(RespuestaGeneral respuesta)
    {
        if (respuesta.Exito)
            return Ok(respuesta);

        if (respuesta.Datos?.ToString() == "FORBIDDEN")
            return StatusCode(StatusCodes.Status403Forbidden, new RespuestaGeneral
            {
                Exito = false,
                Mensaje = respuesta.Mensaje,
                Datos = null
            });

        if (respuesta.Datos?.ToString() == "NOT_FOUND")
            return NotFound(new RespuestaGeneral
            {
                Exito = false,
                Mensaje = respuesta.Mensaje,
                Datos = null
            });

        return BadRequest(respuesta);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarCursoSolicitud solicitud)
    {
        var administradorId = ObtenerUsuarioId();
        var respuesta = await _cursoServicio.RegistrarAsync(solicitud, administradorId);
        return Responder(respuesta);
    }

    [HttpGet]
    [Authorize(Roles = "Administrador,Maestro,Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsultarTodos([FromQuery] bool? soloActivos = null)
    {
        var usuarioId = ObtenerUsuarioId();
        var rol = ObtenerRol();
        var respuesta = await _cursoServicio.ConsultarTodosAsync(usuarioId, rol, soloActivos);
        return Responder(respuesta);
    }

    [HttpGet("{cursoId:int}")]
    [Authorize(Roles = "Administrador,Maestro,Alumno")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarPorId(int cursoId)
    {
        var usuarioId = ObtenerUsuarioId();
        var rol = ObtenerRol();
        var respuesta = await _cursoServicio.ConsultarPorIdAsync(cursoId, usuarioId, rol);
        return Responder(respuesta);
    }

    [HttpGet("maestro/{maestroId:int}")]
    [Authorize(Roles = "Maestro,Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorMaestro(int maestroId, [FromQuery] bool? soloActivos = null)
    {
        var usuarioActualId = ObtenerUsuarioId();
        var rol = ObtenerRol();
        var respuesta = await _cursoServicio.ConsultarPorMaestroAsync(maestroId, usuarioActualId, rol, soloActivos);
        return Responder(respuesta);
    }

    [HttpGet("alumno/{alumnoId:int}")]
    [Authorize(Roles = "Alumno,Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarPorAlumno(int alumnoId, [FromQuery] bool? soloActivos = null)
    {
        var usuarioActualId = ObtenerUsuarioId();
        var rol = ObtenerRol();
        var respuesta = await _cursoServicio.ConsultarPorAlumnoAsync(alumnoId, usuarioActualId, rol, soloActivos);
        return Responder(respuesta);
    }

    [HttpPut("{cursoId:int}")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Actualizar(int cursoId, [FromBody] ActualizarCursoSolicitud solicitud)
    {
        var administradorId = ObtenerUsuarioId();
        var respuesta = await _cursoServicio.ActualizarAsync(cursoId, solicitud, administradorId);
        return Responder(respuesta);
    }

    [HttpPatch("{cursoId:int}/desactivar")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Desactivar(int cursoId)
    {
        var administradorId = ObtenerUsuarioId();
        var respuesta = await _cursoServicio.DesactivarAsync(cursoId, administradorId);
        return Responder(respuesta);
    }

    [HttpPut("{cursoId:int}/maestro")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CambiarMaestro(int cursoId, [FromBody] CambiarMaestroCursoSolicitud solicitud)
    {
        var administradorId = ObtenerUsuarioId();
        var respuesta = await _cursoServicio.CambiarMaestroAsync(cursoId, solicitud, administradorId);
        return Responder(respuesta);
    }

    [HttpGet("{cursoId:int}/historial-maestros")]
    [Authorize(Roles = "Administrador,Maestro")]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespuestaGeneral), StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarHistorialMaestros(int cursoId)
    {
        var usuarioId = ObtenerUsuarioId();
        var rol = ObtenerRol();
        var respuesta = await _cursoServicio.ConsultarHistorialMaestrosAsync(cursoId, usuarioId, rol);
        return Responder(respuesta);
    }
}