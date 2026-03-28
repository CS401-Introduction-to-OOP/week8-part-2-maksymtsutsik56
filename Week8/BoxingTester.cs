namespace Week8;

public static class BoxingTester
{
    public static void Test()
    {
        // Assigning an int variable, stored on stack
        int a = 10;

        // Boxing in variable into object type, the value goes on heap, "b" stores reference
        object b = a;

        // Unboxing object varivale with casting to int, now value again will be stroed in stack
        int c = (int)b;

        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(c);

    }
}