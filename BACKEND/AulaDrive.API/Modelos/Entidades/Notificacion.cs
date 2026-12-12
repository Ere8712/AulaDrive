namespace AulaDrive.API.Modelos.Entidades;

public class Notificacion
{
    public int NotificacionId { get; set; }
    public int UsuarioId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public int? ReferenciaId { get; set; }
    public bool Leida { get; set; }
    public DateTime FechaCreacion { get; set; }
}