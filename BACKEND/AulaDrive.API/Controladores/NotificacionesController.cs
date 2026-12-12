using System.Security.Claims;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AulaDrive.API.Controladores;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificacionesController : ControllerBase
{
    private readonly INotificacionServicio _notificacionServicio;

    public NotificacionesController(INotificacionServicio notificacionServicio)
    {
        _notificacionServicio = notificacionServicio;
    }

    private int ObtenerUsuarioId()
    {
        var valor = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : 0;
    }

    [HttpPost]
    [Authorize(Roles = "Administrador,Maestro")]
    public async Task<IActionResult> Registrar([FromBody] RegistrarNotificacionSolicitud solicitud)
    {
        var respuesta = await _notificacionServicio.RegistrarAsync(solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet]
    [Authorize(Roles = "Administrador,Maestro,Alumno")]
    public async Task<IActionResult> ConsultarPorUsuario()
    {
        var usuarioId = ObtenerUsuarioId();
        var respuesta = await _notificacionServicio.ConsultarPorUsuarioAsync(usuarioId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("{notificacionId:int}")]
    [Authorize(Roles = "Administrador,Maestro,Alumno")]
    public async Task<IActionResult> ConsultarPorId(int notificacionId)
    {
        var usuarioId = ObtenerUsuarioId();
        var respuesta = await _notificacionServicio.ConsultarPorIdAsync(notificacionId, usuarioId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPatch("{notificacionId:int}/leer")]
    [Authorize(Roles = "Administrador,Maestro,Alumno")]
    public async Task<IActionResult> MarcarLeida(int notificacionId)
    {
        var usuarioId = ObtenerUsuarioId();
        var respuesta = await _notificacionServicio.MarcarLeidaAsync(notificacionId, usuarioId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("pendientes")]
    [Authorize(Roles = "Administrador,Maestro,Alumno")]
    public async Task<IActionResult> ConsultarPendientes()
    {
        var usuarioId = ObtenerUsuarioId();
        var respuesta = await _notificacionServicio.ConsultarPendientesAsync(usuarioId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }
}