using Microsoft.Data.SqlClient;

namespace AulaDrive.API.Utilerias;

public class ConexionBD
{
    private readonly string _cadenaConexion;

    public ConexionBD(IConfiguration configuration)
    {
        _cadenaConexion = configuration.GetConnectionString("AulaDriveBD")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'AulaDriveBD'.");
    }

    public SqlConnection CrearConexion() => new(_cadenaConexion);
}