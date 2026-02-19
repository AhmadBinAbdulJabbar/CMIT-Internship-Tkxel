using System;

interface I1
{
    void InterfaceMethod();
}


interface I2
{
    void InterfaceMethod();
}

public class Program : I1, I2
{
    //void I1.InterfaceMethod()
    //{
    //    Console.WriteLine("I1 Interface Method");
    //}
    //void I2.InterfaceMethod()
    //{
    //    Console.WriteLine("I2 Interface Method");
    //}


//default interface method
    public void InterfaceMethod()
    {
        Console.WriteLine("I1 Interface Method");
    }
    void I2.InterfaceMethod()
    {
        Console.WriteLine("I2 Interface Method");
    }

    public static void Main()
    {
        Program P = new Program();
        //P.InterfaceMethod();

        //P.interfaceMethod() // error if default is not made

        //((I1)P).InterfaceMethod();
        //((I2)P).InterfaceMethod();


        P.InterfaceMethod(); // default interface method will be called
        ((I2)P).InterfaceMethod();


    }
}

