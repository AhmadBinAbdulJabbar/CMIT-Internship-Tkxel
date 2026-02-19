using System;

public class ExceptionHandlingAbuse
{
    public static void Main()
    {
        try
        {
            Console.WriteLine("Please enter a number: ");
            int Numerator;

            bool isNumeratorConversionSuccessful =  Int32.TryParse(Console.ReadLine(), out Numerator);

            if (isNumeratorConversionSuccessful)
            {
                Console.WriteLine("Please enter Denominator: ");

                int Denominator;
                bool isDenominatorConversionSuccessful = Int32.TryParse(Console.ReadLine(), out Denominator);

                if(isDenominatorConversionSuccessful && Denominator != 0)
                {
                    int Result = Numerator / Denominator;
                    Console.WriteLine("Result = {0}", Result);
                }
                else
                {
                    if(Denominator == 0)
                    {
                        Console.WriteLine("Denominator cannot be zero.");
                    }
                    else
                    {
                        Console.WriteLine("Denominator should be a valid number between {0} && {1}", Int32.MinValue, Int32.MaxValue);
                    }
                }
            }
            else
            {
                Console.WriteLine("Numerator should be a valid number between {0} && {1}", Int32.MinValue, Int32.MaxValue);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An unexpected error occurred: " + ex.Message);
        }

    }
} 