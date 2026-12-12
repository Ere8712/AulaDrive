using System.Data;
using AulaDrive.API.Modelos.Entidades;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.BaseDatos.Repositorios;

public class CursoRepositorio
{
    private readonly ConexionBD _conexionBD;

    public CursoRepositorio(ConexionBD conexionBD)
    {
        _conexionBD = conexionBD;
    }

    public async Task<int> RegistrarAsync(string nombre, string? descripcion, int maestroResponsableId, int administradorId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_RegistrarCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 120).Value = nombre;
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 500).Value =
            (object?)descripcion ?? DBNull.Value;
        cmd.Parameters.Add("@MaestroResponsableId", SqlDbType.Int).Value = maestroResponsableId;
        cmd.Parameters.Add("@AdministradorId", SqlDbType.Int).Value = administradorId;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task<List<Curso>> ConsultarTodosAsync(bool? soloActivos = null)
    {
        var lista = new List<Curso>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarCursos", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value =
            (object?)soloActivos ?? DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(MapearCurso(reader));
        }

        return lista;
    }

    public async Task<Curso?> ConsultarPorIdAsync(int cursoId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarCursoPorId", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return MapearCurso(reader);
    }

    public async Task<List<Curso>> ConsultarPorMaestroAsync(int maestroId, bool? soloActivos = null)
    {
        var lista = new List<Curso>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarCursosPorMaestro", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;
        cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value =
            (object?)soloActivos ?? DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(MapearCurso(reader));
        }

        return lista;
    }

    public async Task<List<Curso>> ConsultarPorAlumnoAsync(int alumnoId, bool? soloActivos = null)
    {
        var lista = new List<Curso>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarCursosPorAlumno", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;
        cmd.Parameters.Add("@SoloActivos", SqlDbType.Bit).Value =
            (object?)soloActivos ?? DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(MapearCurso(reader));
        }

        return lista;
    }

    public async Task<string> ActualizarAsync(int cursoId, string nombre, string? descripcion, int administradorId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ActualizarCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 120).Value = nombre;
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 500).Value =
            (object?)descripcion ?? DBNull.Value;
        cmd.Parameters.Add("@AdministradorId", SqlDbType.Int).Value = administradorId;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Curso actualizado correctamente.";
    }

    public async Task<string> DesactivarAsync(int cursoId, int administradorId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_DesactivarCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@AdministradorId", SqlDbType.Int).Value = administradorId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
            return reader.GetString(reader.GetOrdinal("Mensaje"));

        return "Curso desactivado correctamente.";
    }

    public async Task<string> CambiarMaestroAsync(int cursoId, int maestroNuevoId, int administradorId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_CambiarMaestroCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@MaestroNuevoId", SqlDbType.Int).Value = maestroNuevoId;
        cmd.Parameters.Add("@AdministradorId", SqlDbType.Int).Value = administradorId;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Maestro cambiado correctamente.";
    }

    public async Task<List<HistorialMaestrosCurso>> ConsultarHistorialMaestrosAsync(int cursoId)
    {
        var lista = new List<HistorialMaestrosCurso>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarHistorialMaestrosPorCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new HistorialMaestrosCurso
            {
                HistorialId = reader.GetInt32(reader.GetOrdinal("HistorialId")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                MaestroAnteriorId = reader.IsDBNull(reader.GetOrdinal("MaestroAnteriorId"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("MaestroAnteriorId")),
                CodigoMaestroAnterior = reader.IsDBNull(reader.GetOrdinal("CodigoMaestroAnterior"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CodigoMaestroAnterior")),
                NombreMaestroAnterior = reader.IsDBNull(reader.GetOrdinal("NombreMaestroAnterior"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("NombreMaestroAnterior")),
                MaestroNuevoId = reader.GetInt32(reader.GetOrdinal("MaestroNuevoId")),
                CodigoMaestroNuevo = reader.IsDBNull(reader.GetOrdinal("CodigoMaestroNuevo"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("CodigoMaestroNuevo")),
                NombreMaestroNuevo = reader.IsDBNull(reader.GetOrdinal("NombreMaestroNuevo"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("NombreMaestroNuevo")),
                FechaCambio = reader.GetDateTime(reader.GetOrdinal("FechaCambio")),
                UsuarioCambioId = reader.IsDBNull(reader.GetOrdinal("UsuarioCambioId"))
                    ? null
                    : reader.GetInt32(reader.GetOrdinal("UsuarioCambioId"))
            });
        }

        return lista;
    }

    private static Curso MapearCurso(SqlDataReader reader)
    {
        return new Curso
        {
            CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            Descripcion = reader.IsDBNull(reader.GetOrdinal("Descripcion"))
                ? null
                : reader.GetString(reader.GetOrdinal("Descripcion")),
            MaestroResponsableId = reader.GetInt32(reader.GetOrdinal("MaestroResponsableId")),
            CodigoMaestro = reader.IsDBNull(reader.GetOrdinal("CodigoMaestro"))
                ? null
                : reader.GetString(reader.GetOrdinal("CodigoMaestro")),
            NombreMaestro = reader.IsDBNull(reader.GetOrdinal("NombreMaestro"))
                ? null
                : reader.GetString(reader.GetOrdinal("NombreMaestro")),
            ApellidoPaternoMaestro = reader.IsDBNull(reader.GetOrdinal("ApellidoPaternoMaestro"))
                ? null
                : reader.GetString(reader.GetOrdinal("ApellidoPaternoMaestro")),
            ApellidoMaternoMaestro = reader.IsDBNull(reader.GetOrdinal("ApellidoMaternoMaestro"))
                ? null
                : reader.GetString(reader.GetOrdinal("ApellidoMaternoMaestro")),
            Activo = reader.GetBoolean(reader.GetOrdinal("Activo")),
            FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
            FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
        };
    }
}