namespace AulaDrive.API.Modelos.Respuestas;

public class RespuestaGeneral
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public object? Datos { get; set; }

    public static RespuestaGeneral Ok(string mensaje, object? datos = null) => new()
    {
        Exito = true,
        Mensaje = mensaje,
        Datos = datos
    };

    public static RespuestaGeneral Error(string mensaje, object? datos = null) => new()
    {
        Exito = false,
        Mensaje = mensaje,
        Datos = datos
    };
}