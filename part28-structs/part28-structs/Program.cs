using System;
using System.Security.Cryptography;

public struct Customer
{
    private int _id;
    private string _name;

    public string Name
    {
        get { return _name; }
        set { this._name = value;}
    }

    public int ID
    {
        get { return _id; }
        set { this._id = value;}
    }

    public Customer(int Id, string Name)
    {
        this._id = Id;
        this._name = Name;  
    }

    public void PrintDetails()
    {
        Console.WriteLine($"Customer ID: {this._id}, Name: {this._name}");
    }


}

public class Program
{
    public static void Main()
    {
        Customer C1 = new Customer(101, "Mark");
        C1.PrintDetails();


        Customer C2 = new Customer();
        C2.ID = 102;
        C2.Name = "John";
        C2.PrintDetails();

        Customer C3 = new Customer
        {
            ID = 103,
            Name = "Rob"
        };



    }
}


