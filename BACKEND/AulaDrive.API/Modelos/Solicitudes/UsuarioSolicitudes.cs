namespace AulaDrive.API.Modelos.Solicitudes;

public class RegistrarUsuarioSolicitud
{
    public string Usuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public int RolId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
}

public class ActualizarUsuarioSolicitud
{
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string? NuevaContrasena { get; set; }
}

public class CambiarEstadoUsuarioSolicitud
{
    public bool Activo { get; set; }
}