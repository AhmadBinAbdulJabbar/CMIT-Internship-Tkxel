// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;

class Program
{
    public static void Main()
    {
        //Program p = new Program();
        //p.EvenNumbers();

        Program.EvenNumbers(30);

        Program P = new Program();
        int Sum = P.Add(10, 20);

        Console.WriteLine("Sum = {0}", Sum);

    }

    public int Add(int FN, int SN)
    {
        Program.EvenNumbers(20);
        return FN + SN;

    }

    public static void EvenNumbers(int Target)
    {
        int start = 0;
        while(start <= Target)
        {
            Console.WriteLine(start);
            start += 2;
        }
    }
}
