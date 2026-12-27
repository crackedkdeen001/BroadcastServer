using System.Net;
using BroadcastServer.Interfaces;
using Fleck;


namespace BroadcastServer;

public class BroadcastServer : IBroadcastServer
{
    private WebSocketServer _server;
    private List<IWebSocketConnection> _connections;

    public BroadcastServer(int port)
    {
        _server = new($"ws://127.0.0.1:{port}");
        _connections = [];
    }

    public void Start()
    {
        _server.Start(ws =>
        {
            ws.OnOpen = () =>
            {
                _connections.Add(ws);
                Console.WriteLine($"{ws.ConnectionInfo.Id} is connected to us");
                Console.WriteLine($"Connected clients: {_connections.Count}");
            };
            ws.OnClose = () =>
            {
                Console.WriteLine($"{ws.ConnectionInfo.Id} has been disconnected");
                _connections.Remove(ws);
            };
            ws.OnMessage = message =>
            {
                Console.WriteLine($"Message received, broadcasting to connected clients...");
                foreach (var webSocketConnection in _connections)
                {
                    webSocketConnection.Send(message);
                }
            };
        });

        Console.WriteLine("Press enter to stop connection");
        Console.ReadLine();
    }
}