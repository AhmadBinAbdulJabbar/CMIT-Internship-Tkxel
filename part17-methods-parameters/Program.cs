// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

class Program
{
    public static void Main()
    {
        //int i = 0;
        //SimpleMethod(ref i);

        //Console.WriteLine(i);

        //int Total = 0;
        //int Product = 0;
        //Calculate(10, 20, out Total, out Product);

        ////Console.WriteLine("The sum of {0} and {1} is {2}.", 10, 20, Total);
        //Console.WriteLine("Sum = {0} and Product = {1}.", Total, Product);


        //int? x = 10;
        //int? y = x;

        //x = 20;
        //Console.WriteLine(y);
        //int[] Numbers = new int[3];
        //Numbers[0] = 101;
        //Numbers[1] = 102;
        //Numbers[2] = 103;

        //ParamsMethod();
        //ParamsMethod(Numbers);
        //int[] arr = {1,2,3,4,5};
        //ParamsMethod(arr);
        //ParamsMethod(1,2,3,4,5);
    
        //Console.WriteLine(stu.rollno);
    }  

    public static void SimpleMethod(ref int j)
    {
        j = 101;
    }

    public static void Calculate(int FN, int SN, out int SUM, out int Product)
    {
        SUM = FN + SN;
        Product = FN * SN;
    }

    public static void ParamsMethod(params int[] Numbers)
    {
        Console.WriteLine("There are {0} elements", Numbers.Length);
        foreach(int i in Numbers)
        {
            Console.WriteLine(i);
        }
    }

}


class Person
{
    public int _cnic;
    protected string _name;

    public Person()
    {
            
    }
    public Person(int Id, string Name)
    {
        this._cnic = Id;
        this._name = Name;
        Console.WriteLine("parent const");
    }

}


class Student : Person
{
    public Student()
    {
            
    }
    public int rollno { get; set; } = 10;
    public Student(int Id, string Name, int rollNo) : base(Id, Name)
    {
        Console.WriteLine("child const");
        Console.WriteLine("Rollno: {0}", rollno);
        _name = "test";
        Console.WriteLine("Student Roll No: {0}", _name);
    }

}



