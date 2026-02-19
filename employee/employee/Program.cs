using System;
using System.Collections.Generic;

// Parent (base) class
class Employee
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public int age { get; set; } = 10;

    protected Employee(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    // Virtual/abstract method to be overridden
    public virtual void PrintFullName()
    {
        Console.WriteLine($"{FirstName} {LastName}");
    }
}

// Child class 1
class FullTimeEmployee : Employee
{
    public new int age { get; set; } = 15;
    public FullTimeEmployee(string firstName, string lastName)
        : base(firstName, lastName)
    {
    }

    public override void PrintFullName()
    {
        Console.WriteLine($"[Full-Time] {FirstName} {LastName} - {age}");
    }
}

// Child class 2
class PartTimeEmployee : FullTimeEmployee
{
    public new int age { get; set; } = 20;
    public PartTimeEmployee(string firstName, string lastName)
        : base(firstName, lastName) { }

    public override void PrintFullName()
    {
        //Console.WriteLine($"[Part-Time] {FirstName} {LastName} - {base.age}");
        Console.WriteLine($"[Part-Time] {FirstName} {LastName} - {((Employee)this).age}");
    }
}

class Program
{
    static void Main()
    {
        List<Employee> employees = new List<Employee>();

        employees.Add(new FullTimeEmployee("Ahmad", "Jabbar"));
        employees.Add(new PartTimeEmployee("Ali", "Khan"));

        foreach (Employee e in employees)
        {
            // Polymorphism: correct version called for each object
            e.PrintFullName();
        }

        Console.ReadLine();
    }
}



//class Employee
//{
//    protected virtual int BaseAge => 10;

//    public virtual int Age => BaseAge;
//}

//class FullTimeEmployee : Employee
//{
//    protected override int BaseAge => base.BaseAge + 5; // 10 + 5 = 15
//}

//class PartTimeEmployee : FullTimeEmployee
//{
//    protected override int BaseAge => base.BaseAge + 5; // 15 + 5 = 20

//    public void Print()
//    {
//        Console.WriteLine($"Employee level age: {((Employee)this).Age}");
//        Console.WriteLine($"FullTime level age: {base.Age}");
//        Console.WriteLine($"PartTime level age: {Age}");
//    }
//}


//class Program
//{
//    static void Main()
//    {
//        PartTimeEmployee pte = new PartTimeEmployee();
//        pte.Print();
//    }
//}