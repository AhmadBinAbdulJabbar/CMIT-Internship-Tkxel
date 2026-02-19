// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;

class Circle
{
    //static float _PI = 3.141F;
    public static float _PI;
    int _Radius;

    static Circle()
    {
        Console.WriteLine("Static constructor called");
        Circle._PI = 3.141F;
    }


    public Circle(int Radius)
    {
        Console.WriteLine("instance constructor called");
        this._Radius = Radius;
    }

//     <<static void Print()
//    {
////
//    }

    public float Area()
    {
        //return this._PI * this._Radius * this._Radius;
        return Circle._PI * this._Radius * this._Radius;
    }

}

class Program
{
    public static void Main()
    {
        Console.WriteLine(Circle._PI);
        //Circle c1 = new Circle(5);
        //float Area1 = c1.Area();
        //Console.WriteLine("Area = {0}", Area1);

        //Circle c2 = new Circle(10);
        //float Area2 = c2.Area();
        //Console.WriteLine("Area = {0}", Area2); 

    }
}


