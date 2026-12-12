using AulaDrive.API.BaseDatos.Repositorios;
using AulaDrive.API.Modelos.Respuestas;
using AulaDrive.API.Modelos.Solicitudes;
using AulaDrive.API.Servicios.Interfaces;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Servicios.Implementaciones;

public class AuthServicio : IAuthServicio
{
    private readonly UsuarioRepositorio _usuarioRepositorio;
    private readonly GeneradorToken _generadorToken;

    public AuthServicio(UsuarioRepositorio usuarioRepositorio, GeneradorToken generadorToken)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _generadorToken = generadorToken;
    }

    public async Task<RespuestaGeneral> LoginAsync(LoginSolicitud solicitud)
    {
        if (string.IsNullOrWhiteSpace(solicitud.Usuario) || string.IsNullOrWhiteSpace(solicitud.Contrasena))
            return RespuestaGeneral.Error("Debes ingresar tu usuario y contraseña.");

        try
        {
            var usuario = await _usuarioRepositorio.ObtenerUsuarioParaLoginAsync(solicitud.Usuario.Trim());
            if (usuario is null || !usuario.Activo)
                return RespuestaGeneral.Error("Credenciales inválidas o usuario inactivo.");

            var contrasenaValida = EncriptadorContrasenas.Verificar(solicitud.Contrasena, usuario.ContrasenaHash);
            if (!contrasenaValida)
                return RespuestaGeneral.Error("Credenciales inválidas.");

            var nombreCompleto = string.Join(" ", new[]
            {
                usuario.Nombre,
                usuario.ApellidoPaterno,
                usuario.ApellidoMaterno
            }.Where(s => !string.IsNullOrWhiteSpace(s)));

            var token = _generadorToken.Generar(
                usuario.UsuarioId,
                usuario.CodigoUsuario,
                nombreCompleto,
                usuario.NombreRol);

            return RespuestaGeneral.Ok("Inicio de sesión exitoso.", new
            {
                token,
                usuario = new
                {
                    usuario.UsuarioId,
                    usuario.CodigoUsuario,
                    usuario.RolId,
                    Rol = usuario.NombreRol,
                    usuario.Nombre,
                    usuario.ApellidoPaterno,
                    usuario.ApellidoMaterno,
                    NombreCompleto = nombreCompleto
                }
            });
        }
        catch (SqlException ex)
        {
            return RespuestaGeneral.Error(ex.Message);
        }
    }
}