namespace NewMaloBot.Models;

public class ThankYouFihData : SaveableData<ThankYouFihData>
{
    protected override string FileName => "thank_you_fihs.json";
    public Dictionary<ulong, uint> ThankYouFihMap { get; } = new();
}