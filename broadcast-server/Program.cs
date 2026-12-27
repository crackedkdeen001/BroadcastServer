using System.CommandLine;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using FleckWebSocketException = Fleck.WebSocketException;
using WebSocketException = System.Net.WebSockets.WebSocketException;

namespace BroadcastServer;

class Program
{
    static async Task Main(String[] args)
    {
        RootCommand rootCommand = new();
        var startCommand = new Command("start", "Used to start the websocket server");
        var connectCommand = new Command("connect", "Connects a client to a Websocket server");
        
        Argument<int> portNumber = new("port")
        {
            Description = "The port to run the websocket server",
            DefaultValueFactory = port => 8099
        };

        Argument<string> serverUrl = new("ServerUrl")
        {
            Description = "The URL of the websocket server",
            DefaultValueFactory = serverUrl => "ws://localhost:8099"
        };

        Option<string> typeOption = new("--type", "-t")
        {
            Description = "Type of client that is connecting, sending or receiving",
            DefaultValueFactory = result => "send",
            Required = true
        };
        
       typeOption.Validators.Add(result =>
       {
           if (result.Tokens.Count == 0)
           {
               return;
           }

           string value = result.Tokens.Single().Value.ToLowerInvariant();
           string[] validValues = ["send", "receive", "s", "e"];

           if (!validValues.Contains(value))
           {
               result.AddError($"Argument '{value}' not recognized. Must be one of: 's[end]', 'r[eceive]'");
           }
       }); 
        
        startCommand.Arguments.Add(portNumber);
        startCommand.SetAction(parseResult =>
        {
            try
            {
                var port = parseResult.GetValue(portNumber);

                var websocketServer = new BroadcastServer(port);
                websocketServer.Start();

            }
            catch (SocketException e)
            {
                PrintColouredError(e.Message);
            }
            catch (UriFormatException e)
            {
                PrintColouredError(e.Message);   
            }
        });
        
        connectCommand.Arguments.Add(serverUrl);
        connectCommand.Options.Add(typeOption);
        connectCommand.SetAction(async parseResult =>
        {
            try
            {
                var serverUri = parseResult.GetValue(serverUrl);
                var type = parseResult.GetValue(typeOption);

                string[] validSend = ["s", "send"];
                string[] validReceive = ["r", "receive"];

                var websocketClient = new BroadcastClient(serverUri);
                await websocketClient.ConnectToServerAsync();

                if (validSend.Contains(type))
                {
                    await websocketClient.SendMessageAsync();
                }
                else if (validReceive.Contains(type))
                {
                    await websocketClient.ReceiveMessageAsync();
                }
            }
            catch (UriFormatException e)
            {
                PrintColouredError(e.Message);
            }
            catch (WebSocketException e)
            {
                PrintColouredError(e.Message);
            }
        });
        
        rootCommand.Subcommands.Add(startCommand);
        rootCommand.Subcommands.Add(connectCommand);
        await rootCommand.Parse(args).InvokeAsync();
    }


    private static void PrintColouredError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
    }
}
