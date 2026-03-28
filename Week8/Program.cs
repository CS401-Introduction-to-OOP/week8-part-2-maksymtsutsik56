namespace Week8;
class Program
{
    public static void Main()
    {
        //BoxingTester.Test();

        
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;


        p2.X = 2; p2.Y = 1;

        Console.WriteLine(p1);
        Console.WriteLine(p2);
        // Reference type demo
        PointRef r1 = new PointRef { X = 1, Y = 2 };
        PointRef r2 = r1;
        // TODO: modify r2 and print both r1 and r2
        Console.WriteLine();
        // Boxing demo
        BoxingTester.Test();
    }
    
}

