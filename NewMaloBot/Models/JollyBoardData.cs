namespace NewMaloBot.Models;

public class JollyBoardData : SaveableData<JollyBoardData>
{
    protected override string FileName => "jolly_board.json";
    public Dictionary<ulong, ulong> JollyBoardEntries { get; } = new();
}
