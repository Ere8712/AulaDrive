using System.Data;
using AulaDrive.API.Modelos.Entidades;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.BaseDatos.Repositorios;

public class EntregaRepositorio
{
    private readonly ConexionBD _conexionBD;

    public EntregaRepositorio(ConexionBD conexionBD)
    {
        _conexionBD = conexionBD;
    }

    public async Task<int> RegistrarAsync(
        int actividadId,
        int alumnoId,
        string? textoEntrega,
        string? enlaceDrive)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_RegistrarEntrega", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@ActividadId", SqlDbType.Int).Value = actividadId;
        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;
        cmd.Parameters.Add("@TextoEntrega", SqlDbType.VarChar, -1).Value =
            (object?)textoEntrega ?? DBNull.Value;
        cmd.Parameters.Add("@EnlaceDrive", SqlDbType.VarChar, 1000).Value =
            (object?)enlaceDrive ?? DBNull.Value;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task<List<Entrega>> ConsultarPorActividadMaestroAsync(int actividadId, int maestroId)
    {
        var lista = new List<Entrega>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarEntregasPorActividad", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@ActividadId", SqlDbType.Int).Value = actividadId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Entrega
            {
                EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
                ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
                AlumnoId = reader.GetInt32(reader.GetOrdinal("AlumnoId")),
                CodigoAlumno = reader.GetString(reader.GetOrdinal("CodigoAlumno")),
                NombreAlumno = reader.GetString(reader.GetOrdinal("Nombre")),
                ApellidoPaternoAlumno = reader.GetString(reader.GetOrdinal("ApellidoPaterno")),
                ApellidoMaternoAlumno = reader.IsDBNull(reader.GetOrdinal("ApellidoMaterno"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ApellidoMaterno")),
                TextoEntrega = reader.IsDBNull(reader.GetOrdinal("TextoEntrega"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("TextoEntrega")),
                EnlaceDrive = reader.IsDBNull(reader.GetOrdinal("EnlaceDrive"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("EnlaceDrive")),
                FechaEntrega = reader.GetDateTime(reader.GetOrdinal("FechaEntrega")),
                EsTardia = reader.GetBoolean(reader.GetOrdinal("EsTardia")),
                FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
            });
        }

        return lista;
    }

    public async Task<List<Entrega>> ConsultarPorActividadAlumnoAsync(int actividadId, int alumnoId)
    {
        var lista = new List<Entrega>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarEntregasPorAlumno", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var actId = reader.GetInt32(reader.GetOrdinal("ActividadId"));
            if (actId != actividadId)
                continue;

            lista.Add(new Entrega
            {
                EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
                ActividadId = actId,
                TituloActividad = reader.GetString(reader.GetOrdinal("TituloActividad")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                NombreCurso = reader.GetString(reader.GetOrdinal("NombreCurso")),
                AlumnoId = alumnoId,
                TextoEntrega = reader.IsDBNull(reader.GetOrdinal("TextoEntrega"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("TextoEntrega")),
                EnlaceDrive = reader.IsDBNull(reader.GetOrdinal("EnlaceDrive"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("EnlaceDrive")),
                FechaEntrega = reader.GetDateTime(reader.GetOrdinal("FechaEntrega")),
                EsTardia = reader.GetBoolean(reader.GetOrdinal("EsTardia")),
                FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion")),
                Calificacion = reader.IsDBNull(reader.GetOrdinal("Calificacion"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("Calificacion")),
                Observaciones = reader.IsDBNull(reader.GetOrdinal("Observaciones"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Observaciones")),
                FechaCalificacion = reader.IsDBNull(reader.GetOrdinal("FechaCalificacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaCalificacion"))
            });
        }

        return lista;
    }

    public async Task<Entrega?> ConsultarPorIdAsync(int entregaId, int maestroId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarEntregaPorId", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@EntregaId", SqlDbType.Int).Value = entregaId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Entrega
        {
            EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
            ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
            TituloActividad = reader.GetString(reader.GetOrdinal("TituloActividad")),
            AlumnoId = reader.GetInt32(reader.GetOrdinal("AlumnoId")),
            CodigoAlumno = reader.GetString(reader.GetOrdinal("CodigoAlumno")),
            NombreAlumno = reader.GetString(reader.GetOrdinal("Nombre")),
            ApellidoPaternoAlumno = reader.GetString(reader.GetOrdinal("ApellidoPaterno")),
            ApellidoMaternoAlumno = reader.IsDBNull(reader.GetOrdinal("ApellidoMaterno"))
                ? null
                : reader.GetString(reader.GetOrdinal("ApellidoMaterno")),
            TextoEntrega = reader.IsDBNull(reader.GetOrdinal("TextoEntrega"))
                ? null
                : reader.GetString(reader.GetOrdinal("TextoEntrega")),
            EnlaceDrive = reader.IsDBNull(reader.GetOrdinal("EnlaceDrive"))
                ? null
                : reader.GetString(reader.GetOrdinal("EnlaceDrive")),
            FechaEntrega = reader.GetDateTime(reader.GetOrdinal("FechaEntrega")),
            EsTardia = reader.GetBoolean(reader.GetOrdinal("EsTardia")),
            FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
        };
    }

    public async Task<string> ActualizarAsync(
        int entregaId,
        int alumnoId,
        string? textoEntrega,
        string? enlaceDrive)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ActualizarEntrega", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@EntregaId", SqlDbType.Int).Value = entregaId;
        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;
        cmd.Parameters.Add("@TextoEntrega", SqlDbType.VarChar, -1).Value =
            (object?)textoEntrega ?? DBNull.Value;
        cmd.Parameters.Add("@EnlaceDrive", SqlDbType.VarChar, 1000).Value =
            (object?)enlaceDrive ?? DBNull.Value;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Entrega actualizada correctamente.";
    }
}