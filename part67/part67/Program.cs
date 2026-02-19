using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;


namespace Part67
{
    class Program
    {
        static void Main(string[] args)
        {
            AddNumbers(1, 2);
            //AddNumbers(1, 2, 3, 4, 5);
            AddNumbers(1, 2, new int[] { 3, 4, 5 });
            Test(1, c: 5);
        }


        public static void AddNumbers(int firstNumber, int secondNumber, [OptionalAttribute] int[] restOfNumbers)
        {
            int result = firstNumber + secondNumber;
            if (restOfNumbers != null)
            {
                foreach (int num in restOfNumbers)
                {
                    result += num;
                }
            }

            Console.WriteLine($"Sum = {result}");
        }

        // Named Parameters
        public static void Test(int a, int b = 10, int c = 2)
        {
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("c = " + c);
        }



        // specify default value for the parameter
        //public static void AddNumbers(int firstNumber, int secondNumber, int[] restOfNumbers = null)
        //{
        //    int result = firstNumber + secondNumber;
        //    if (restOfNumbers != null)
        //    {
        //        foreach (int num in restOfNumbers)
        //        {
        //            result += num;
        //        }
        //    }

        //    Console.WriteLine($"Sum = {result}");
        //}


        // using method overloading
        //public static void AddNumbers(int firstNumber, int secondNumber)
        //{
        //    AddNumbers(firstNumber, secondNumber, null);

        //}

        //public static void AddNumbers(int firstNumber, int secondNumber, int[] restOfNumbers)
        //{
        //    int result = firstNumber + secondNumber;
        //    if (restOfNumbers != null)
        //    {
        //        foreach (int num in restOfNumbers)
        //        {
        //            result += num;
        //        }
        //    }

        //    Console.WriteLine($"Sum = {result}");
        //}

        // using parameters arrays
        //public static void AddNumbers(int firstNumber, int secondNumber, params object[] restOfNumbers)
        //{
        //    int result = firstNumber + secondNumber;
        //    if (restOfNumbers != null)
        //    {
        //        foreach (int num in restOfNumbers)
        //        {
        //            result += num;
        //        }
        //    }

        //    Console.WriteLine($"Sum = {result}");
        //}

    }


}