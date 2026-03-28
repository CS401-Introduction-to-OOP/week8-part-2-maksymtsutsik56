namespace Week8;
class Program
{
    public static void Main()
    {

    }
}

public class DataItem
{
    public string Id { get; set; } = string.Empty;
    public byte[] Payload { get; set; } = Array.Empty<byte>();
    public long GetSize() => Payload.Length;
}


public class DataContainer<T> where T : DataItem
{
    private readonly List<T> _items = new();
    public void AddItem(T item)
    {
        _items.Add(item);
    }
    public long GetTotalSize()
    {
        return _items.Sum(x => x.GetSize());
    }
}