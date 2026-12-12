using System.Data;
using AulaDrive.API.Modelos.Entidades;
using AulaDrive.API.Utilerias;
using Microsoft.Data.SqlClient;

namespace AulaDrive.API.BaseDatos.Repositorios;

public class InscripcionRepositorio
{
    private readonly ConexionBD _conexionBD;

    public InscripcionRepositorio(ConexionBD conexionBD)
    {
        _conexionBD = conexionBD;
    }

    public async Task<int> InscribirAlumnoAsync(int cursoId, int alumnoId, int administradorId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_InscribirAlumno", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;
        cmd.Parameters.Add("@AlumnoId", SqlDbType.Int).Value = alumnoId;
        cmd.Parameters.Add("@AdministradorId", SqlDbType.Int).Value = administradorId;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    public async Task<string> DesinscribirAlumnoAsync(int inscripcionId, int administradorId)
    {
        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_DesinscribirAlumno", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@InscripcionId", SqlDbType.Int).Value = inscripcionId;
        cmd.Parameters.Add("@AdministradorId", SqlDbType.Int).Value = administradorId;

        await conn.OpenAsync();
        var resultado = await cmd.ExecuteScalarAsync();
        return resultado?.ToString() ?? "Alumno desinscrito correctamente.";
    }

    public async Task<List<Inscripcion>> ConsultarAlumnosPorCursoAsync(int cursoId)
    {
        var lista = new List<Inscripcion>();

        await using var conn = _conexionBD.CrearConexion();
        await using var cmd = new SqlCommand("sp_ConsultarInscripcionesPorCurso", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@CursoId", SqlDbType.Int).Value = cursoId;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Inscripcion
            {
                InscripcionId = reader.GetInt32(reader.GetOrdinal("InscripcionId")),
                CursoId = reader.GetInt32(reader.GetOrdinal("CursoId")),
                AlumnoId = reader.GetInt32(reader.GetOrdinal("AlumnoId")),
                CodigoAlumno = reader.GetString(reader.GetOrdinal("CodigoAlumno")),
                NombreAlumno = reader.GetString(reader.GetOrdinal("Nombre")),
                ApellidoPaternoAlumno = reader.GetString(reader.GetOrdinal("ApellidoPaterno")),
                ApellidoMaternoAlumno = reader.IsDBNull(reader.GetOrdinal("ApellidoMaterno"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("ApellidoMaterno")),
                FechaInscripcion = reader.GetDateTime(reader.GetOrdinal("FechaInscripcion")),
                Activa = reader.GetBoolean(reader.GetOrdinal("Activa"))
            });
        }

        return lista;
    }
}