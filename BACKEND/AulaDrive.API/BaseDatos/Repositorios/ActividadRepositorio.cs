using System.Data;
using AulaDrive.API.Modelos.Entidades;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.BaseDatos.Repositorios;

public class ActividadRepositorio
{
    private readonly ConexionBD _conexionBD;

    public ActividadRepositorio(ConexionBD conexionBD)
    {
        _conexionBD = conexionBD;
    }

    public async Task<int> RegistrarAsync(
        int cursoId,
        int maestroId,
        string titulo,
        string instrucciones,
        DateTime fechaLimite)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_RegistrarActividad", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;
        cmd.Parameters.Add("@Titulo", SqlDbType.VarChar, 150).Value = titulo;
        cmd.Parameters.Add("@Instrucciones", SqlDbType.VarChar, -1).Value = instrucciones;
        cmd.Parameters.Add("@FechaLimite", SqlDbType.DateTime2).Value = fechaLimite;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task<List<Actividad>> ConsultarPorCursoMaestroAsync(int cursoId, int maestroId)
    {
        var lista = new List<Actividad>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarActividadesPorCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var estadoEfectivo = reader.GetString(reader.GetOrdinal("EstadoEfectivo"));
            var estadoBd = reader.GetString(reader.GetOrdinal("EstadoBD"));

            lista.Add(new Actividad
            {
                ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                Titulo = reader.GetString(reader.GetOrdinal("Titulo")),
                Instrucciones = reader.GetString(reader.GetOrdinal("Instrucciones")),
                FechaPublicacion = reader.GetDateTime(reader.GetOrdinal("FechaPublicacion")),
                FechaLimite = reader.GetDateTime(reader.GetOrdinal("FechaLimite")),
                Estado = estadoEfectivo,
                EstadoEfectivo = estadoEfectivo,
                EstadoBD = estadoBd,
                FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
                FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
            });
        }

        return lista;
    }

    public async Task<List<Actividad>> ConsultarPorCursoAlumnoAsync(int cursoId, int alumnoId)
    {
        var lista = new List<Actividad>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarActividadesAlumnoPorCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var estadoEfectivo = reader.GetString(reader.GetOrdinal("EstadoEfectivo"));
            var estadoBd = reader.GetString(reader.GetOrdinal("EstadoBD"));

            lista.Add(new Actividad
            {
                ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                Titulo = reader.GetString(reader.GetOrdinal("Titulo")),
                Instrucciones = reader.GetString(reader.GetOrdinal("Instrucciones")),
                FechaPublicacion = reader.GetDateTime(reader.GetOrdinal("FechaPublicacion")),
                FechaLimite = reader.GetDateTime(reader.GetOrdinal("FechaLimite")),
                Estado = estadoEfectivo,
                EstadoEfectivo = estadoEfectivo,
                EstadoBD = estadoBd
            });
        }

        return lista;
    }

    public async Task<Actividad?> ConsultarPorIdMaestroAsync(int actividadId, int maestroId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarActividadPorId", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@ActividadId", SqlDbType.Int).Value = actividadId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var estadoEfectivo = reader.GetString(reader.GetOrdinal("EstadoEfectivo"));
        var estadoBd = reader.GetString(reader.GetOrdinal("EstadoBD"));

        return new Actividad
        {
            ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
            CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
            Titulo = reader.GetString(reader.GetOrdinal("Titulo")),
            Instrucciones = reader.GetString(reader.GetOrdinal("Instrucciones")),
            FechaPublicacion = reader.GetDateTime(reader.GetOrdinal("FechaPublicacion")),
            FechaLimite = reader.GetDateTime(reader.GetOrdinal("FechaLimite")),
            Estado = estadoEfectivo,
            EstadoEfectivo = estadoEfectivo,
            EstadoBD = estadoBd,
            FechaCreacion = reader.GetDateTime(reader.GetOrdinal("FechaCreacion")),
            FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
        };
    }

    public async Task<Actividad?> ConsultarPorIdAlumnoAsync(int actividadId, int alumnoId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarActividadAlumnoPorId", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@ActividadId", SqlDbType.Int).Value = actividadId;
        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var estadoEfectivo = reader.GetString(reader.GetOrdinal("EstadoEfectivo"));
        var estadoBd = reader.GetString(reader.GetOrdinal("EstadoBD"));

        return new Actividad
        {
            ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
            CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
            NombreCurso = reader.IsDBNull(reader.GetOrdinal("NombreCurso"))
                ? null
                : reader.GetString(reader.GetOrdinal("NombreCurso")),
            Titulo = reader.GetString(reader.GetOrdinal("Titulo")),
            Instrucciones = reader.GetString(reader.GetOrdinal("Instrucciones")),
            FechaPublicacion = reader.GetDateTime(reader.GetOrdinal("FechaPublicacion")),
            FechaLimite = reader.GetDateTime(reader.GetOrdinal("FechaLimite")),
            Estado = estadoEfectivo,
            EstadoEfectivo = estadoEfectivo,
            EstadoBD = estadoBd
        };
    }

    public async Task<string> ActualizarAsync(
        int actividadId,
        int maestroId,
        string titulo,
        string instrucciones,
        DateTime fechaLimite)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ActualizarActividad", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@ActividadId", SqlDbType.Int).Value = actividadId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;
        cmd.Parameters.Add("@Titulo", SqlDbType.VarChar, 150).Value = titulo;
        cmd.Parameters.Add("@Instrucciones", SqlDbType.VarChar, -1).Value = instrucciones;
        cmd.Parameters.Add("@FechaLimite", SqlDbType.DateTime2).Value = fechaLimite;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Actividad actualizada correctamente.";
    }

    public async Task<string> CerrarAsync(int actividadId, int maestroId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_CerrarActividad", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@ActividadId", SqlDbType.Int).Value = actividadId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Actividad cerrada correctamente.";
    }

    public async Task<string> ReabrirAsync(
        int actividadId,
        int maestroId,
        string titulo,
        string instrucciones,
        DateTime fechaLimiteNueva)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ReabrirActividad", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@ActividadId", SqlDbType.Int).Value = actividadId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;
        cmd.Parameters.Add("@Titulo", SqlDbType.VarChar, 150).Value = titulo;
        cmd.Parameters.Add("@Instrucciones", SqlDbType.VarChar, -1).Value = instrucciones;
        cmd.Parameters.Add("@FechaLimiteNueva", SqlDbType.DateTime2).Value = fechaLimiteNueva;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Actividad reabierta correctamente.";
    }
}