namespace Week8;
class Program
{
    public static void Main()
    {
        //   
    }
}

public class DataItem
{
    public string Id { get; set; } = string.Empty;
    public byte[] Payload { get; set; } = Array.Empty<byte>();
    public long GetSize() => Payload.Length;
}