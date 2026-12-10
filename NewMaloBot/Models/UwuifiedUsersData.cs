namespace NewMaloBot.Models;

public class UwuifiedUsersData : SaveableData<UwuifiedUsersData>
{
    protected override string FileName => "uwuified_users.json";
    public HashSet<ulong> UserIds { get; set; } = [];
}