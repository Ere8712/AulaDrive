using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AulaDrive.API.Controladores;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthServicio _authServicio;

    public AuthController(IAuthServicio authServicio)
    {
        _authServicio = authServicio;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginSolicitud solicitud)
    {
        var respuesta = await _authServicio.LoginAsync(solicitud);
        return respuesta.Exito ? Ok(respuesta) : BadRequest(respuesta);
    }
}