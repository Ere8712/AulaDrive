namespace AulaDrive.API.Modelos.Entidades;

public class Usuario
{
    public int UsuarioId { get; set; }
    public string CodigoUsuario { get; set; } = string.Empty;
    public int RolId { get; set; }
    public string NombreRol { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string ContrasenaHash { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}