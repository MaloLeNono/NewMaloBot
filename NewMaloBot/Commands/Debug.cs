using DSharpPlus.Commands;

namespace NewMaloBot.Commands;

[Command("debug")]
public static class Debug
{
    private const ulong MaloId = 1078153197258031104;

    private static async ValueTask RespondError(CommandContext ctx) => await ctx.RespondAsync("This is a debug command, only Malo is allowed to run these.");
}