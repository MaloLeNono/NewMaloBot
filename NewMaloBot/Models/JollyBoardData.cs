using NewMaloBot.Helpers;

namespace NewMaloBot.Models;

public class JollyBoardData
{
    private const string FileName = "jolly_board.json";

    public Dictionary<ulong, JollyBoardEntry> JollyBoardEntries { get; private set; } = new();

    public static JollyBoardData Load()
    {
        JollyBoardData data = new();

        if (JsonFileLoader.LoadFile(FileName, out Dictionary<ulong, JollyBoardEntry>? entries) && entries is not null)
        {
            data.JollyBoardEntries = entries;
        }

        return data;
    }

    public void Save() => JsonFileLoader.SaveFile(FileName, JollyBoardEntries);
}
