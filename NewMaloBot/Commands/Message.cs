using System.ComponentModel;
using DSharpPlus.Commands;
using DSharpPlus.Commands.ArgumentModifiers;
using NewMaloBot.Helpers;

namespace NewMaloBot.Commands;

[Command("message")]
public static class Message
{
    [Command("send")]
    [Description("Sends a message in the current channel")]
    public static async ValueTask Send(CommandContext ctx, [Description("Message to send"), MinMaxLength(1, 2000)] string message)
    {
        await ctx.Channel.SendMessageAsync(message);
        await ctx.RespondAsync(EphemeralMessageHelper.Create("Sent message."));
    }
}