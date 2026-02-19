// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Please enter your target?");
        int Usertarget = int.Parse(Console.ReadLine());

        int Start = 0;

        while (Start <= Usertarget)
        {
            //Console.WriteLine(Start);
            Console.Write(Start + " ");
            Start += 2;
        }
    }
}


