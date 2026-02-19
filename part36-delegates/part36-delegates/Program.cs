using System;


public delegate void HelloFunctionDelegate(string strMessage);

class Program
{
    public static void Main()
    {
        // A delegate is a type safe function pointer
        HelloFunctionDelegate del = new HelloFunctionDelegate(Hello);
        del("Delegate is passing the string test to hello");

    }

    public static void Hello(string strMessage)
    {
        Console.WriteLine(strMessage);
    }


}