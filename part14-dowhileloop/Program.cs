// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!"); 

using System;

class Program
{
    static void Main(string[] args)
    {
        string UserChoice = "";

        do
        {
            Console.WriteLine("Please enter your target?");
            int UserTarget = int.Parse(Console.ReadLine());

            int Start = 0;

            while (Start <= UserTarget)
            {
                Console.WriteLine(Start);
                Start += 2;
            }


            do
            {
                Console.WriteLine("Do you want to continue? (yes/no)?");
                UserChoice = Console.ReadLine().ToLower();

                if (UserChoice != "yes" && UserChoice != "no")
                {
                    Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
                }
            }
            while (UserChoice != "yes" && UserChoice != "no");
        }
        while (UserChoice == "yes");
        
    }
}
