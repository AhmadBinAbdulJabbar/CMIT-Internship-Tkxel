// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Hello, World!");
        Add(2, 3);
    }

    public static void Add(int FN, int SN)
    {
        Console.WriteLine("Sum = {0}", FN + SN);
    }

    public static void Add(float FN, float SN)
    {
        Console.WriteLine("Sum = {0}", FN + SN);
    }
    public static void Add(int FN, int SN, int TN)
    {
        Console.WriteLine("Sum = {0}", FN + SN + TN);
    }

    public static void Add(int FN, int SN, out int Sum)
    {
        Console.WriteLine("Sum = {0}", FN + SN);
        Sum = FN + SN;
    }


    public static void Add(int FN, int SN, int TN, int FTN)
    {
        Console.WriteLine("Sum = {0}", FN + SN + TN + FTN);
    }


}

