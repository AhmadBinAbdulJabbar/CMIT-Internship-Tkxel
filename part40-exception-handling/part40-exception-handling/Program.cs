//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;
using System.IO;

class ExceptionHandling
{
    public static void Main(string[] args)
    {
        StreamReader streamReader = null;
        //StreamReader streamReader = new StreamReader("\"C:\\Sample Files\\Data.txt\"");
        try
        {
            streamReader = new StreamReader(@"C:\Sample Files\Data1.txt");
            Console.WriteLine(streamReader.ReadToEnd());
        }
        //catch(Exception ex) {
        //    Console.WriteLine(ex.Message);
        //    Console.WriteLine();
        //    Console.WriteLine();
        //    Console.WriteLine(ex.StackTrace);
        //}
        catch(FileNotFoundException ex)
        {
            Console.WriteLine("The file you are trying to access does not exist. Please check the file path and try again.", ex.FileName);
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine(ex.StackTrace);
        }
        finally
        {
            if (streamReader != null)
            {
                streamReader.Close();
            }
            Console.WriteLine("Executing the finally block.");
        }
    }
}




