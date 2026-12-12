using System.Data;
using AulaDrive.API.Modelos.Entidades;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.BaseDatos.Repositorios;

public class UsuarioRepositorio
{
    private readonly ConexionBD _conexionBD;

    public UsuarioRepositorio(ConexionBD conexionBD)
    {
        _conexionBD = conexionBD;
    }

    public async Task<List<Rol>> ConsultarRolesAsync()
    {
        var lista = new List<Rol>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarRoles", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Rol
            {
                RolId = reader.GetInt32(reader.GetOrdinal("RolId")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Descripcion"))
            });
        }

        return lista;
    }

    public async Task<Usuario?> ObtenerUsuarioParaLoginAsync(string usuario)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ObtenerUsuarioParaLogin", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 20).Value = usuario;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Usuario
        {
            UsuarioId = reader.GetInt32(reader.GetOrdinal("UsuarioId")),
            CodigoUsuario = reader.GetString(reader.GetOrdinal("Usuario")),
            RolId = reader.GetInt32(reader.GetOrdinal("RolId")),
            NombreRol = reader.GetString(reader.GetOrdinal("NombreRol")),
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            ApellidoPaterno = reader.GetString(reader.GetOrdinal("ApellidoPaterno")),
            ApellidoMaterno = reader.IsDBNull(reader.GetOrdinal("ApellidoMaterno"))
                ? null
                : reader.GetString(reader.GetOrdinal("ApellidoMaterno")),
            ContrasenaHash = reader.GetString(reader.GetOrdinal("ContrasenaHash")),
            Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
        };
    }

    public async Task<int> RegistrarAsync(
        string usuario,
        string contrasenaHash,
        int rolId,
        string nombre,
        string apellidoPaterno,
        string? apellidoMaterno)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_RegistrarUsuario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 20).Value = usuario;
        cmd.Parameters.Add("@ContrasenaHash", SqlDbType.VarChar, 255).Value = contrasenaHash;
        cmd.Parameters.Add("@RolId", SqlDbType.Int).Value = rolId;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
        cmd.Parameters.Add("@ApellidoPaterno", SqlDbType.VarChar, 100).Value = apellidoPaterno;
        cmd.Parameters.Add("@ApellidoMaterno", SqlDbType.VarChar, 100).Value =
            (object?)apellidoMaterno ?? DBNull.Value;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task<List<Usuario>> ConsultarTodosAsync(string? rolNombre = null, bool? soloActivos = null)
    {
        var lista = new List<Usuario>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarUsuarios", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@RolNombre", SqlDbType.VarChar, 50).Value =
            (object?)rolNombre ?? DBNull.Value;
        cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value =
            (object?)soloActivos ?? DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(MapearUsuarioConsulta(reader));
        }

        return lista;
    }

    public async Task<Usuario?> ConsultarPorIdAsync(int usuarioId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarUsuarioPorId", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return MapearUsuarioConsulta(reader);
    }

    public async Task<Usuario?> ConsultarPorCodigoAsync(string codigoUsuario)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarUsuarioPorCodigo", conn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 20).Value = codigoUsuario;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return MapearUsuarioConsulta(reader);
    }

    public async Task<string> ActualizarAsync(
        int usuarioId,
        string nombre,
        string apellidoPaterno,
        string? apellidoMaterno,
        string? nuevaContrasenaHash)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ActualizarUsuario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = nombre;
        cmd.Parameters.Add("@ApellidoPaterno", SqlDbType.VarChar, 100).Value = apellidoPaterno;
        cmd.Parameters.Add("@ApellidoMaterno", SqlDbType.VarChar, 100).Value =
            (object?)apellidoMaterno ?? DBNull.Value;
        cmd.Parameters.Add("@NuevaContrasenaHash", SqlDbType.VarChar, 255).Value =
            (object?)nuevaContrasenaHash ?? DBNull.Value;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Usuario actualizado correctamente.";
    }

    public async Task<string> CambiarEstadoAsync(int usuarioId, bool activo)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_CambiarEstadoUsuario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Estado de usuario actualizado correctamente.";
    }

    private static Usuario MapearUsuarioConsulta(SqlDataReader reader)
    {
        return new Usuario
        {
            UsuarioId = reader.GetInt32(reader.GetOrdinal("UsuarioId")),
            CodigoUsuario = reader.GetString(reader.GetOrdinal("Usuario")),
            RolId = reader.GetInt32(reader.GetOrdinal("RolId")),
            NombreRol = reader.GetString(reader.GetOrdinal("NombreRol")),
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            ApellidoPaterno = reader.GetString(reader.GetOrdinal("ApellidoPaterno")),
            ApellidoMaterno = reader.IsDBNull(reader.GetOrdinal("ApellidoMaterno"))
                ? null
                : reader.GetString(reader.GetOrdinal("ApellidoMaterno")),
            Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
            FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
            FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
        };
    }
}