using System;
class TypeCasting
{
    static void Main(string[] args)
    {
        char myChar = 'a';
        int myInt = myChar;
        long myLong = myInt;
        float myFloat = myLong;
        double myDouble = myFloat;
        Console.WriteLine("Char= " + myChar);
        Console.WriteLine("Int= " + myInt);
        Console.WriteLine("Long= " + myLong);
        Console.WriteLine("myFloat= " + myFloat);
        Console.WriteLine("myDouble= " + myDouble);

    }
}