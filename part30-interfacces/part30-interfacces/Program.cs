
// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

interface ICustomer
{
    void Print();
}

interface I2
{
    void I2Method();    
}

class Customer : ICustomer, I2
{
    public void Print()
    {
        Console.WriteLine("Interface Print Method Implementation in class");
    }

    public void I2Method()
    {
        Console.WriteLine("I2 Method");
    }

}

class Sample
{ }


public class Program
{
    public static void Main()
    {
        Customer C1 = new Customer();
        C1.Print();
    }
}


