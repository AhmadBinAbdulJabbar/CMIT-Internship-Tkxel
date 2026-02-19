// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

class Program
{
    static void Main()
    {
        int[] Numbers = new int[3];

        Numbers[0] = 101;
        Numbers[1] = 102;
        Numbers[2] = 103;

        for(int i = 0; i < Numbers.Length; i++)
        {
            Console.WriteLine(Numbers[i]);
        }

        int j = 0;
        while (j < Numbers.Length)
        {
            Console.WriteLine(Numbers[j]);
            j++;
        }


        foreach(int k in Numbers)
        {
            Console.WriteLine(k);
        }
    }
}
