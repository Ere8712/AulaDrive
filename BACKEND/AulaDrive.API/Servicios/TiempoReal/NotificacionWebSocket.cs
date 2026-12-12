using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace AulaDrive.API.Servicios.TiempoReal;

public class NotificacionWebSocket
{
    private readonly ConcurrentDictionary<int, ConcurrentBag<WebSocket>> _conexiones = new();

    public async Task ManejarConexionAsync(int usuarioId, WebSocket webSocket)
    {
        var sockets = _conexiones.GetOrAdd(usuarioId, _ => new ConcurrentBag<WebSocket>());
        sockets.Add(webSocket);

        var buffer = new byte[1024 * 4];

        try
        {
            while (webSocket.State == WebSocketState.Open)
            {
                var resultado = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                if (resultado.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(
                        WebSocketCloseStatus.NormalClosure,
                        "Conexión cerrada por el cliente.",
                        CancellationToken.None);
                    break;
                }
            }
        }
        finally
        {
            RemoverSocket(usuarioId, webSocket);
        }
    }

    public async Task EnviarAUsuarioAsync(int usuarioId, object payload)
    {
        if (!_conexiones.TryGetValue(usuarioId, out var sockets))
            return;

        var json = JsonSerializer.Serialize(payload);
        var bytes = Encoding.UTF8.GetBytes(json);
        var segment = new ArraySegment<byte>(bytes);

        foreach (var socket in sockets.ToArray())
        {
            if (socket.State == WebSocketState.Open)
            {
                try
                {
                    await socket.SendAsync(segment, WebSocketMessageType.Text, true, CancellationToken.None);
                }
                catch
                {
                    RemoverSocket(usuarioId, socket);
                }
            }
            else
            {
                RemoverSocket(usuarioId, socket);
            }
        }
    }

    private void RemoverSocket(int usuarioId, WebSocket objetivo)
    {
        if (!_conexiones.TryGetValue(usuarioId, out var sockets))
            return;

        var vigentes = new ConcurrentBag<WebSocket>(
            sockets.Where(s => s != objetivo && s.State == WebSocketState.Open));

        if (vigentes.IsEmpty)
            _conexiones.TryRemove(usuarioId, out _);
        else
            _conexiones[usuarioId] = vigentes;
    }
}