using System.Net.WebSockets;
using System.Text;

namespace BroadcastServer;


public class BroadcastClient
{
    private Uri _serverUri;
    private ClientWebSocket _webSocket;

    public BroadcastClient(string serverUri)
    {
        ClientWebSocket ws = new();
        _webSocket = ws;
        _serverUri = new Uri(serverUri);
        if (_serverUri.Scheme == "wss")
        {
            throw new UriFormatException("Encrypted Websocket is not supported, please use 'ws://'");
        }
    }

    public async Task ConnectToServerAsync()
    {
        await _webSocket.ConnectAsync(_serverUri, CancellationToken.None);
    }

    public async Task SendMessageAsync()
    {
        while (true)
        {
            Console.Write("Enter a Message to Send (Type q to disconnect): ");
            string? message = Console.ReadLine();

            while (string.IsNullOrEmpty(message))
            {
                Console.Write("Message cannot be empty: ");
                message = Console.ReadLine();
            }

            if (message == "q")
            {
                await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "good", default);
                return;
            }
            var messageBytes = Encoding.UTF8.GetBytes(message);
            await _webSocket.SendAsync(messageBytes, WebSocketMessageType.Text, true,default);
        }
    }

    public async Task ReceiveMessageAsync()
    {
        while (_webSocket.State == WebSocketState.Open)
        {
            var buffer = new byte[1024];
            var receivedMessage = await _webSocket.ReceiveAsync(buffer, default);
            string messageString = Encoding.UTF8.GetString(buffer, 0, receivedMessage.Count);
        
            Console.WriteLine($"Received Message: {messageString}");
        }
    }

}