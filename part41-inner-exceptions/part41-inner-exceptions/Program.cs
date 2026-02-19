//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;
using System.IO;

class InnerException
{
    public static void Main()
    {
        try
        {
            try
            {
                Console.WriteLine("Enter First Number: ");
                int FN = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Second Number: ");
                int SN = Convert.ToInt32(Console.ReadLine());

                int Result = FN / SN;

                Console.WriteLine("Result: " + Result);
            }
            catch (Exception ex)
            {
                string filePath = @"C:\Sample Files\Log1.txt";
                if (File.Exists(filePath))
                {
                    StreamWriter sw = new StreamWriter(filePath);
                    sw.Write(ex.GetType().Name);
                    sw.WriteLine();
                    sw.Write(ex.Message);
                    sw.Close();
                    Console.WriteLine("There is a problem, please try later. ");
                }
                else
                {
                    throw new FileNotFoundException(filePath + " is not present");
                }
            }
        }
        catch(Exception exception)
        {
            Console.WriteLine("Current Exception = {0}", exception.GetType().Name);
            if(exception.InnerException != null)
            {
                Console.WriteLine("Inner Exception = {0}", exception.InnerException.GetType().Name);
            }
        }

    }
}

