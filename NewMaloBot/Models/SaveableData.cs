using NewMaloBot.Helpers;

namespace NewMaloBot.Models;

public abstract class SaveableData<T> where T : SaveableData<T>, new()
{
    protected abstract string FileName { get; }

    public static T Load()
    {
        T data = new();

        if (JsonFileLoader.LoadFile(data.FileName, out T? loaded) && loaded is not null)
        {
            return loaded;
        }

        return data;
    }

    public void Save() => JsonFileLoader.SaveFile(FileName, this);
}