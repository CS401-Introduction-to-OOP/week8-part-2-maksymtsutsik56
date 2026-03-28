namespace Week8;
class Program
{
    public static void Main()
    {
        var file = new FileResource("report.txt");
        using var network = new NetworkResource("api.company.local");
        var manager = new ResourceManager<Resource>();

        // TODO:
        manager.Add(file);
        manager.Add(network);

        manager.OpenAll();

        file.Dispose();

        manager.CloseAll();

        Console.WriteLine("Done.");


    }



}






