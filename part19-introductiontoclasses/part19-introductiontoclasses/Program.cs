// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

class Customer
{
    string _firstName;
    string _lastName;


    public Customer() : this("No FirstName Provided", "No LastName Provided")
    { }
    public Customer(string FirstName, string LastName)
    {
        //_firstName = FirstName;
        //_lastName = LastName;

        this._firstName = FirstName;
        this._lastName = LastName;

    }

    public void PrintFullName()
    {
        Console.WriteLine("Full Name: = {0} {1}", this._firstName, this._lastName);
    }

    ~Customer()
    {
    // Clean up code called by the garbage collector
    }
}

class Program
{
    public static void Main()
    {
        //Customer c1 = new Customer("Ahmad Bin", "Abdul Jabbar");
        Customer c1 = new Customer();
        c1.PrintFullName();

        Customer c2 = new Customer("Ahmad", "Bin"); 

    }
}


