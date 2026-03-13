// See https://aka.ms/new-console-template for more information
using Discord;
using Discord.WebSocket;
using DiscordSender;
using Newtonsoft.Json.Linq;

DiscordSocketClient _client = new DiscordSocketClient();
bool continuar = true;
DiscordMessage message = new DiscordMessage()
{
    Message = Environment.GetCommandLineArgs()[1]
};

try
{
    await _client.LoginAsync(TokenType.Bot, message.DiscordToken);
    await _client.StartAsync();

    _client.Ready += _client_Ready;

    while (continuar) ;

}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
    
}

Task _client_Ready()
{
    var t = message.Send(_client);
    while (!t.IsCompleted) ;
    continuar = false;
    return t;
    
}




