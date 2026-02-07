using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Результат: " + Summator(10, 5));
    }
    public static int Summator(int a, int b) => a + b;
}