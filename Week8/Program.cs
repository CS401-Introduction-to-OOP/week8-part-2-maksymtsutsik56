namespace Week8;
class Program
{
    public static void Main()
    {
        var container = new DataContainer<DataItem>();
        for (int i = 0; i < 10000; i++)
        {
            var item = new DataItem
            {
                Id = $"item-{i}",
                Payload = new byte[1024]
            };
            container.AddItem(item);
        }
        Console.WriteLine($"Total size before GC: {container.GetTotalSize()} bytes");

        GC.Collect();
        Console.WriteLine("GC.Collect() was called.");
        Console.WriteLine($"Total size after GC: {container.GetTotalSize()} bytes");

        // This happens because all of that happens if the "Main" stack frame, and the references are stored here, so garbage collector, even when forced do not delete any items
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