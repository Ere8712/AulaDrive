using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class UsuarioServicio : IUsuarioServicio
{
    private readonly UsuarioRepositorio _usuarioRepositorio;

    public UsuarioServicio(UsuarioRepositorio usuarioRepositorio)
    {
        _usuarioRepositorio = usuarioRepositorio;
    }

    public async Task<RespuestaGeneral> ConsultarRolesAsync()
    {
        try
        {
            var roles = await _usuarioRepositorio.ConsultarRolesAsync();
            return RespuestaGeneral.Ok("Roles consultados correctamente.", roles);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> RegistrarAsync(RegistrarUsuarioSolicitud solicitud)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Usuario) ||
            string.IsNullOrWhiteSpace(solicitud.Contrasena) ||
            string.IsNullOrWhiteSpace(solicitud.Nombre) ||
            string.IsNullOrWhiteSpace(solicitud.ApellidoPaterno) ||
            solicitud.RolId <= 0)
        {
            return RespuestaGeneral.Error("Faltan campos obligatorios para registrar el usuario.");
        }

        try
        {
            var hash = EncriptadorContrasenas.Hashear(solicitud.Contrasena);
            var nuevoId = await _usuarioRepositorio.RegistrarAsync(
                solicitud.Usuario.Trim(),
                hash,
                solicitud.RolId,
                solicitud.Nombre.Trim(),
                solicitud.ApellidoPaterno.Trim(),
                string.IsNullOrWhiteSpace(solicitud.ApellidoMaterno) ? null : solicitud.ApellidoMaterno.Trim());

            return RespuestaGeneral.Ok("Usuario registrado correctamente.", new { UsuarioId = nuevoId });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarTodosAsync(string? rolNombre = null, bool? soloActivos = null)
    {
        try
        {
            var usuarios = await _usuarioRepositorio.ConsultarTodosAsync(rolNombre, soloActivos);
            return RespuestaGeneral.Ok("Usuarios consultados correctamente.", usuarios);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorIdAsync(int usuarioId)
    {
        if (usuarioId <= 0)
            return RespuestaGeneral.Error("El identificador de usuario no es válido.");

        try
        {
            var usuario = await _usuarioRepositorio.ConsultarPorIdAsync(usuarioId);
            if (usuario is null)
                return RespuestaGeneral.Error("Usuario no encontrado.");

            return RespuestaGeneral.Ok("Usuario consultado correctamente.", usuario);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ConsultarPorCodigoAsync(string codigoUsuario)
    {
        if (string.IsNullOrWhiteSpace(codigoUsuario))
            return RespuestaGeneral.Error("El código de usuario es obligatorio.");

        try
        {
            var usuario = await _usuarioRepositorio.ConsultarPorCodigoAsync(codigoUsuario.Trim());
            if (usuario is null)
                return RespuestaGeneral.Error("Usuario no encontrado.");

            return RespuestaGeneral.Ok("Usuario consultado correctamente.", usuario);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> ActualizarAsync(int usuarioId, ActualizarUsuarioSolicitud solicitud)
    {
        if (usuarioId <= 0 ||
            string.IsNullOrWhiteSpace(solicitud.Nombre) ||
            string.IsNullOrWhiteSpace(solicitud.ApellidoPaterno))
        {
            return RespuestaGeneral.Error("Datos incompletos para actualizar el usuario.");
        }

        try
        {
            string? nuevoHash = string.IsNullOrWhiteSpace(solicitud.NuevaContrasena)
                ? null
                : EncriptadorContrasenas.Hashear(solicitud.NuevaContrasena);

            var mensaje = await _usuarioRepositorio.ActualizarAsync(
                usuarioId,
                solicitud.Nombre.Trim(),
                solicitud.ApellidoPaterno.Trim(),
                string.IsNullOrWhiteSpace(solicitud.ApellidoMaterno) ? null : solicitud.ApellidoMaterno.Trim(),
                nuevoHash);

            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }

    public async Task<RespuestaGeneral> CambiarEstadoAsync(int usuarioId, bool activo)
    {
        if (usuarioId <= 0)
            return RespuestaGeneral.Error("El identificador de usuario no es válido.");

        try
        {
            var mensaje = await _usuarioRepositorio.CambiarEstadoAsync(usuarioId, activo);
            return RespuestaGeneral.Ok(mensaje);
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}