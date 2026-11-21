using System.ComponentModel;
using System.Text;
using DSharpPlus.Commands;

namespace NewMaloBot.Commands;

[Command("Misc")]
public static class Miscellaneous
{
    private static readonly Dictionary<char, string> MorseTable = new()
    {
        { 'a', ".-" },
        { 'b', "-..." },
        { 'c', "-.-." },
        { 'd', "-.." },
        { 'e', "." },
        { 'f', "..-." },
        { 'g', "--." },
        { 'h', "...." },
        { 'i', ".." },
        { 'j', ".---" },
        { 'k', "-.-" },
        { 'l', ".-.." },
        { 'm', "--" },
        { 'n', "-." },
        { 'o', "---" },
        { 'p', ".--." },
        { 'q', "--.-" },
        { 'r', ".-." },
        { 's', "..." },
        { 't', "-" },
        { 'u', "..-" },
        { 'v', "...-" },
        { 'w', ".--" },
        { 'x', "-..-" },
        { 'y', "-.--" },
        { 'z', "--.." },
        { '0', "-----" },
        { '1', ".----" },
        { '2', "..---" },
        { '3', "...--" },
        { '4', "....-" },
        { '5', "....." },
        { '6', "-...." },
        { '7', "--..." },
        { '8', "---.." },
        { '9', "----." },
    };
    
    [Command("morse")]
    [Description("Translate to morse code")]
    public static async ValueTask Morse(CommandContext ctx, [Description("Message to translate")] string message)
    {
        StringBuilder outputBuilder = new();

        foreach (var letter in message.ToLowerInvariant())
        {
            if (letter == ' ')
            {
                if (outputBuilder.Length > 0 && outputBuilder[^1] != '/')
                    outputBuilder.Append("/ ");
            }
            else if (MorseTable.TryGetValue(letter, out string? morse))
            {
                outputBuilder.Append(morse).Append(' ');
            }
        }
        
        string result = outputBuilder.ToString().TrimEnd(' ', '/');

        await ctx.RespondAsync("```"  + result  + "```");
    }
}