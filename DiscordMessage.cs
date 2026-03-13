using Discord;
using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace DiscordSender
{
    public class DiscordMessage
    {
        public String DiscordToken { get; set; } = "";

        public ulong ChannelId { get; set; } = 0;
        public String Message { get; set; }

        public async Task Send(DiscordSocketClient _client)
        {
            var channel = _client.GetChannel(ChannelId) as IMessageChannel;

            if (channel != null)
            {
                channel.SendMessageAsync($"{DateTime.Now.ToString()} {Message}");
            }
        }
        
    }
}
