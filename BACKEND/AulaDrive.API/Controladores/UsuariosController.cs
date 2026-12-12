using System.Security.Claims;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AulaDrive.API.Controladores;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioServicio _usuarioServicio;

    public UsuariosController(IUsuarioServicio usuarioServicio)
    {
        _usuarioServicio = usuarioServicio;
    }

    [HttpGet("roles")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ConsultarRoles()
    {
        var respuesta = await _usuarioServicio.ConsultarRolesAsync();
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPost]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Registrar([FromBody] RegistrarUsuarioSolicitud solicitud)
    {
        var respuesta = await _usuarioServicio.RegistrarAsync(solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ConsultarTodos([FromQuery] string? rolNombre = null, [FromQuery] bool? soloActivos = null)
    {
        var respuesta = await _usuarioServicio.ConsultarTodosAsync(rolNombre, soloActivos);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("{usuarioId:int}")]
    [Authorize(Roles = "Administrador,Maestro,Alumno")]
    public async Task<IActionResult> ConsultarPorId(int usuarioId)
    {
        if (!User.IsInRole("Administrador"))
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(claimId, out var idToken) || idToken != usuarioId)
                return Forbid();
        }

        var respuesta = await _usuarioServicio.ConsultarPorIdAsync(usuarioId);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpGet("codigo/{codigoUsuario}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> ConsultarPorCodigo(string codigoUsuario)
    {
        var respuesta = await _usuarioServicio.ConsultarPorCodigoAsync(codigoUsuario);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPut("{usuarioId:int}")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> Actualizar(int usuarioId, [FromBody] ActualizarUsuarioSolicitud solicitud)
    {
        var respuesta = await _usuarioServicio.ActualizarAsync(usuarioId, solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }

    [HttpPatch("{usuarioId:int}/estado")]
    [Authorize(Roles = "Administrador")]
    public async Task<IActionResult> CambiarEstado(int usuarioId, [FromBody] CambiarEstadoUsuarioSolicitud solicitud)
    {
        var respuesta = await _usuarioServicio.CambiarEstadoAsync(usuarioId, solicitud.Activo);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }
}