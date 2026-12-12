using System.Data;
using AulaDrive.API.Modelos.Entidades;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.BaseDatos.Repositorios;

public class CalificacionRepositorio
{
    private readonly ConexionBD _conexionBD;

    public CalificacionRepositorio(ConexionBD conexionBD)
    {
        _conexionBD = conexionBD;
    }

    public async Task<int> RegistrarAsync(
        int entregaId,
        int maestroId,
        int calificacion,
        string? observaciones)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_RegistrarCalificacion", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@EntregaId", SqlDbType.Int).Value = entregaId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;
        cmd.Parameters.Add("@Calificacion", SqlDbType.Int).Value = calificacion;
        cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 1000).Value =
            (object?)observaciones ?? DBNull.Value;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task<List<Calificacion>> ConsultarPorCursoAsync(int cursoId, int maestroId)
    {
        var lista = new List<Calificacion>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarCalificacionesPorCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Calificacion
            {
                CalificacionId = reader.GetInt32(reader.GetOrdinal("CalificacionId")),
                EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
                MaestroId = maestroId,
                ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
                TituloActividad = reader.GetString(reader.GetOrdinal("TituloActividad")),
                CursoId = cursoId,
                AlumnoId = reader.GetInt32(reader.GetOrdinal("AlumnoId")),
                CodigoAlumno = reader.GetString(reader.GetOrdinal("CodigoAlumno")),
                NombreAlumno = reader.GetString(reader.GetOrdinal("Nombre")),
                ApellidoPaternoAlumno = reader.GetString(reader.GetOrdinal("ApellidoPaterno")),
                ApellidoMaternoAlumno = reader.IsDBNull(reader.GetOrdinal("ApellidoMaterno"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ApellidoMaterno")),
                ValorCalificacion = reader.GetInt32(reader.GetOrdinal("Calificacion")),
                Observaciones = reader.IsDBNull(reader.GetOrdinal("Observaciones"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Observaciones")),
                FechaCalificacion = reader.GetDateTime(reader.GetOrdinal("FechaCalificacion")),
                FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
            });
        }

        return lista;
    }

    public async Task<Calificacion?> ConsultarPorIdAsync(int calificacionId, int maestroId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarCalificacionPorId", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CalificacionId", SqlDbType.Int).Value = calificacionId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Calificacion
        {
            CalificacionId = reader.GetInt32(reader.GetOrdinal("CalificacionId")),
            EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
            MaestroId = maestroId,
            ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
            TituloActividad = reader.GetString(reader.GetOrdinal("TituloActividad")),
            AlumnoId = reader.GetInt32(reader.GetOrdinal("AlumnoId")),
            CodigoAlumno = reader.GetString(reader.GetOrdinal("CodigoAlumno")),
            NombreAlumno = reader.GetString(reader.GetOrdinal("Nombre")),
            ApellidoPaternoAlumno = reader.GetString(reader.GetOrdinal("ApellidoPaterno")),
            ApellidoMaternoAlumno = reader.IsDBNull(reader.GetOrdinal("ApellidoMaterno"))
                ? null
                : reader.GetString(reader.GetOrdinal("ApellidoMaterno")),
            ValorCalificacion = reader.GetInt32(reader.GetOrdinal("Calificacion")),
            Observaciones = reader.IsDBNull(reader.GetOrdinal("Observaciones"))
                ? null
                : reader.GetString(reader.GetOrdinal("Observaciones")),
            FechaCalificacion = reader.GetDateTime(reader.GetOrdinal("FechaCalificacion")),
            FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
        };
    }

    public async Task<string> ActualizarAsync(
        int calificacionId,
        int maestroId,
        int calificacion,
        string? observaciones)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ActualizarCalificacion", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CalificacionId", SqlDbType.Int).Value = calificacionId;
        cmd.Parameters.Add("@MaestroId", SqlDbType.Int).Value = maestroId;
        cmd.Parameters.Add("@Calificacion", SqlDbType.Int).Value = calificacion;
        cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 1000).Value =
            (object?)observaciones ?? DBNull.Value;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Calificación actualizada e historial registrado correctamente.";
    }

    public async Task<List<Calificacion>> ConsultarPorAlumnoAsync(int alumnoId)
    {
        var lista = new List<Calificacion>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarCalificacionesPorAlumno", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Calificacion
            {
                CalificacionId = reader.GetInt32(reader.GetOrdinal("CalificacionId")),
                EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
                AlumnoId = alumnoId,
                ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
                TituloActividad = reader.GetString(reader.GetOrdinal("TituloActividad")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                NombreCurso = reader.GetString(reader.GetOrdinal("NombreCurso")),
                ValorCalificacion = reader.GetInt32(reader.GetOrdinal("Calificacion")),
                Observaciones = reader.IsDBNull(reader.GetOrdinal("Observaciones"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Observaciones")),
                FechaCalificacion = reader.GetDateTime(reader.GetOrdinal("FechaCalificacion")),
                FechaActualizacion = reader.IsDBNull(reader.GetOrdinal("FechaActualizacion"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("FechaActualizacion"))
            });
        }

        return lista;
    }

    public async Task<List<HistorialCalificaciones>> ConsultarHistorialPorEntregaAsync(int entregaId, int usuarioId)
    {
        var lista = new List<HistorialCalificaciones>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarHistorialCalificacionesPorEntrega", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@EntregaId", SqlDbType.Int).Value = entregaId;
        cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new HistorialCalificaciones
            {
                HistorialCalificacionId = reader.GetInt32(reader.GetOrdinal("HistorialCalificacionId")),
                CalificacionId = reader.GetInt32(reader.GetOrdinal("CalificacionId")),
                EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
                ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
                TituloActividad = reader.GetString(reader.GetOrdinal("TituloActividad")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                NombreCurso = reader.GetString(reader.GetOrdinal("NombreCurso")),
                AlumnoId = reader.GetInt32(reader.GetOrdinal("AlumnoId")),
                CalificacionAnterior = reader.GetInt32(reader.GetOrdinal("CalificacionAnterior")),
                CalificacionNueva = reader.GetInt32(reader.GetOrdinal("CalificacionNueva")),
                ObservacionesAnteriores = reader.IsDBNull(reader.GetOrdinal("ObservacionesAnteriores"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ObservacionesAnteriores")),
                ObservacionesNuevas = reader.IsDBNull(reader.GetOrdinal("ObservacionesNuevas"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ObservacionesNuevas")),
                UsuarioModificacionId = reader.GetInt32(reader.GetOrdinal("UsuarioModificacionId")),
                CodigoUsuarioModificacion = reader.GetString(reader.GetOrdinal("CodigoUsuarioModificacion")),
                NombreUsuarioModificacion = reader.GetString(reader.GetOrdinal("NombreUsuarioModificacion")),
                FechaModificacion = reader.GetDateTime(reader.GetOrdinal("FechaModificacion"))
            });
        }

        return lista;
    }

    public async Task<List<HistorialCalificaciones>> ConsultarHistorialPorAlumnoAsync(int alumnoId)
    {
        var lista = new List<HistorialCalificaciones>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarHistorialCalificacionesPorAlumno", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new HistorialCalificaciones
            {
                HistorialCalificacionId = reader.GetInt32(reader.GetOrdinal("HistorialCalificacionId")),
                CalificacionId = reader.GetInt32(reader.GetOrdinal("CalificacionId")),
                EntregaId = reader.GetInt32(reader.GetOrdinal("EntregaId")),
                AlumnoId = alumnoId,
                ActividadId = reader.GetInt32(reader.GetOrdinal("ActividadId")),
                TituloActividad = reader.GetString(reader.GetOrdinal("TituloActividad")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                NombreCurso = reader.GetString(reader.GetOrdinal("NombreCurso")),
                CalificacionAnterior = reader.GetInt32(reader.GetOrdinal("CalificacionAnterior")),
                CalificacionNueva = reader.GetInt32(reader.GetOrdinal("CalificacionNueva")),
                ObservacionesAnteriores = reader.IsDBNull(reader.GetOrdinal("ObservacionesAnteriores"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ObservacionesAnteriores")),
                ObservacionesNuevas = reader.IsDBNull(reader.GetOrdinal("ObservacionesNuevas"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ObservacionesNuevas")),
                UsuarioModificacionId = reader.GetInt32(reader.GetOrdinal("UsuarioModificacionId")),
                CodigoUsuarioModificacion = reader.GetString(reader.GetOrdinal("CodigoUsuarioModificacion")),
                NombreUsuarioModificacion = reader.GetString(reader.GetOrdinal("NombreUsuarioModificacion")),
                FechaModificacion = reader.GetDateTime(reader.GetOrdinal("FechaModificacion"))
            });
        }

        return lista;
    }
}