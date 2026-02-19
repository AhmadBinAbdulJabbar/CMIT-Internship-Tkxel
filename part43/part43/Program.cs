using System;

public class ExceptionHandlingAbuse
{
    public static void Main()
    {
        try
        {
            Console.WriteLine("Please enter a number: ");
            int Numerator = int.Parse(Console.ReadLine());

            Console.WriteLine("Please enter Denominator: ");
            int Denominator = int.Parse(Console.ReadLine());


            int Result = Numerator / Denominator;
            Console.WriteLine("Result = {0}", Result);
        }
        catch (FormatException)
        {
            Console.WriteLine("Please enter a number.");
        }
        catch(OverflowException)
        {
            Console.WriteLine("Only numbers between {0} and {1} are allowed.", int.MinValue, int.MaxValue);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Denominator cannot be zero.");
        }   

    }
}