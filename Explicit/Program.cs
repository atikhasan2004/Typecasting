using System;
class Typecasting
{
    static void Main(string[] args)
    {
        double d = 83.11223344;
        float f = (float)d;
        long l = (long)f;
        int i = (int)l;
        char c = (char)i;
        Console.WriteLine("Double= " + d);
        Console.WriteLine("Float= " + f);
        Console.WriteLine("Long= " + l);
        Console.WriteLine("Int= " + i);
        Console.WriteLine("Char= " + c);

    }
}
