using NewMaloBot.Models;

namespace NewMaloBot.Services;

public class UwuifiedUsersService
{
    private readonly Lock _lock = new();
    private readonly UwuifiedUsersData _data = UwuifiedUsersData.Load();

    public bool Contains(ulong id)
    {
        lock (_lock)
        {
            return _data.UserIds.Contains(id);
        }
    }

    public bool Add(ulong id)
    {
        lock (_lock)
        {
            if (!_data.UserIds.Add(id))
            {
                return false;
            }
            
            _data.Save();
            return true;
        }
    }

    public bool Remove(ulong id)
    {
        lock (_lock)
        {
            if (!_data.UserIds.Remove(id))
            {
                return false;
            }
            
            _data.Save();
            return true;
        }
    }
}