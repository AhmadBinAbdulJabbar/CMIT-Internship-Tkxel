// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

class Program
{
    static void Main()
    {
        //int num = 10;
        //int dem = 2;

        //int result = num / dem;

        //Console.WriteLine(result);

        //bool? AreYouMajor = null;

        //if (AreYouMajor == true)
        //{
        //    Console.WriteLine("User is Major");
        //}
        //else if (AreYouMajor == false)
        //{
        //    Console.WriteLine("User is not Major");
        //}
        //else
        //{
        //    Console.WriteLine("User Did not answer the question");
        //}

        //int? TicketOnSale = null;
        //int AvaialableTickets = TicketOnSale ?? 0;

        //Console.WriteLine("AvaialableTickets = {0}", AvaialableTickets);

        //string strNumber = "100";
        //int Result = 0;

        //bool IsConversionSuccessful = int.TryParse(strNumber, out Result);

        //if(IsConversionSuccessful)
        //{
        //    Console.WriteLine(Result);
        //}
        //else
        //{
        //    Console.WriteLine("Please Enter a valid number");
        //}

        //SampleClass;

        Console.WriteLine("Please enter a number");

        int UserNumber = int.Parse(Console.ReadLine());

        if(UserNumber == 1)
        {
            Console.WriteLine("Your number is one");
        }
        if (UserNumber == 2)
        {
            Console.WriteLine("Your number is two");
        }

        if (UserNumber == 3)
        {
            Console.WriteLine("Your number is three");
        }
    }
}

/// <summary>
/// This is a sample class and a sample documentation
/// </summary>
//public class SampleClass
//{

//}


