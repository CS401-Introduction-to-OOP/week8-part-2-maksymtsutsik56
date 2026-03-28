namespace Week8;
class Program
{
    public static void Main()
    {
        Point p1 = new Point { X = 1, Y = 2 };
        Point p2 = p1;


        p2.X = 2; p2.Y = 1;

        // It did a copy and put it on heap, but the value of p1 is in stack and independt of p2

        p1.Print();
        p2.Print();

        

        Console.WriteLine();

        PointRef r1 = new PointRef { X = 1, Y = 2 };
        PointRef r2 = r1;

        r2.X = 2; r2.Y = 1;

        // here they have the same reference to same object, so r2's method modifies it, r1 is also affected

        r1.Print();
        r2.Print();

        Console.WriteLine();

        BoxingTester.Test();
    }
    
}

