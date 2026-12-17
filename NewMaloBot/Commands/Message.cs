using System.ComponentModel;
using DSharpPlus.Commands;
using NewMaloBot.Helpers;

namespace NewMaloBot.Commands;

[Command("message")]
public class Message
{
    [Command("send")]
    [Description("Sends a message in the current channel")]
    public async ValueTask Send(CommandContext ctx, string message)
    {
        await ctx.Channel.SendMessageAsync(message);
        await ctx.RespondAsync(EphemeralMessageHelper.Create("Sent message."));
    }
}