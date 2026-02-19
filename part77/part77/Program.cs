using System;

namespace part77
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> numbers = new List<int> { 1, 7,6,2, 3,10,9,8, 4, 5 };

            Console.WriteLine("Numbers before sorting");
            foreach (int number in numbers)
            {
                Console.Write(number + " ");
            }


            numbers.Sort();

            Console.WriteLine("\nNumbers after sorting");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }


            numbers.Reverse();
            Console.WriteLine("\nNumbers in decending order.");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

            List<string> alphabets = new List<string> { "D", "A", "C", "B" };
            Console.WriteLine("\nAlphabets before sorting");
            foreach (string alphabet in alphabets)
            {
                Console.Write(alphabet + " ");
            }

            alphabets.Sort();
            Console.WriteLine("\nAlphabets after sorting");
            foreach (string alphabet in alphabets)
            {
                Console.Write(alphabet + " ");
            }

            alphabets.Reverse();
            Console.WriteLine("\nAlphabets in reverse order");
            foreach (string alphabet in alphabets)
            {
                Console.Write(alphabet + " ");
            }


        }
    }
}