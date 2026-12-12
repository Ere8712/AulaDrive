using System.Data;
using AulaDrive.API.Modelos.Entidades;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.BaseDatos.Repositorios;

public class NotificacionRepositorio
{
    private readonly ConexionBD _conexionBD;

    public NotificacionRepositorio(ConexionBD conexionBD)
    {
        _conexionBD = conexionBD;
    }

    public async Task<int> RegistrarAsync(
        int usuarioId,
        string tipo,
        string titulo,
        string mensaje,
        int? referenciaId = null)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_RegistrarNotificacion", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
        cmd.Parameters.Add("@Tipo", SqlDbType.VarChar, 30).Value = tipo;
        cmd.Parameters.Add("@Titulo", SqlDbType.VarChar, 150).Value = titulo;
        cmd.Parameters.Add("@Mensaje", SqlDbType.VarChar, 500).Value = mensaje;
        cmd.Parameters.Add("@ReferenciaId", SqlDbType.Int).Value =
            (object?)referenciaId ?? DBNull.Value;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task<List<Notificacion>> ConsultarPorUsuarioAsync(int usuarioId)
    {
        var lista = new List<Notificacion>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarNotificacionesPorUsuario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(MapearNotificacion(reader));
        }

        return lista;
    }

    public async Task<Notificacion?> ConsultarPorIdAsync(int notificacionId, int usuarioId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarNotificacionPorId", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@NotificacionId", SqlDbType.Int).Value = notificacionId;
        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return MapearNotificacion(reader);
    }

    public async Task<string> MarcarLeidaAsync(int notificacionId, int usuarioId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_MarcarNotificacionLeida", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@NotificacionId", SqlDbType.Int).Value = notificacionId;
        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Notificación marcada como leída.";
    }

    public async Task<(List<Notificacion> Pendientes, int TotalPendientes)> ConsultarPendientesAsync(int usuarioId)
    {
        var pendientes = new List<Notificacion>();
        var total = 0;

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarNotificacionesPendientes", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            pendientes.Add(MapearNotificacion(reader));
        }

        if (await reader.NextResultAsync() && await reader.ReadAsync())
        {
            total = reader.GetInt32(reader.GetOrdinal("TotalPendientes"));
        }

        return (pendientes, total);
    }

    private static Notificacion MapearNotificacion(SqlDataReader reader)
    {
        return new Notificacion
        {
            NotificacionId = reader.GetInt32(reader.GetOrdinal("NotificacionId")),
            UsuarioId = reader.GetInt32(reader.GetOrdinal("UsuarioId")),
            Tipo = reader.GetString(reader.GetOrdinal("Tipo")),
            Titulo = reader.GetString(reader.GetOrdinal("Titulo")),
            Mensaje = reader.GetString(reader.GetOrdinal("Mensaje")),
            ReferenciaId = reader.IsDBNull(reader.GetOrdinal("ReferenciaId"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("ReferenciaId")),
            Leida = reader.GetBoolean(reader.GetOrdinal("Leida")),
            FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion"))
        };
    }
}