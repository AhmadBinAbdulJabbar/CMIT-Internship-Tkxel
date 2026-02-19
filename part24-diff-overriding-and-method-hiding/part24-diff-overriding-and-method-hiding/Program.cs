using System;
using System.Security.Cryptography.X509Certificates;

public class BaseClass
{
    public virtual void Print()
    {
        Console.WriteLine("I am a Base Class Print Method.");
    }
}

public class DerivedClass : BaseClass
{

    //public override void Print()
    //{
    //    Console.WriteLine("I am a Derived Class Print Method.");
    //}

    // method hidding
    public new void Print()
    {
        Console.WriteLine("I am a Derived Class Print Method.");
    }
}

public class  Program
{
    public static void Main(string[] args)
    {
        //BaseClass baseObj = new BaseClass();
        //baseObj.Print();  // Output: I am a Base Class Print Method.
        //DerivedClass derivedObj = new DerivedClass();
        //derivedObj.Print();  // Output: I am a Derived Class Print Method.
        //BaseClass baseRefDerivedObj = new DerivedClass();
        //baseRefDerivedObj.Print();  // Output: I am a Base Class Print Method.


        BaseClass B = new DerivedClass();
        B.Print();  // Output: I am a Derived Class Print Method.

        DerivedClass D = new DerivedClass();
        D.Print();  // Output: I am a Derived Class Print Method.

    }
}

