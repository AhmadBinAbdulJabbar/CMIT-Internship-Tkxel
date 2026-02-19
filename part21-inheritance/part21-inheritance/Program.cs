// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

public class Employee
{
    public string FirstName;
    public string LastName;
    public string Email;
    

    public void PrintFullName()
    {
        Console.WriteLine(FirstName + " " + LastName);
    }
}


public class FullTimeEmployee : Employee
{
    public float YearlySalary;
}

public class  PartTimeEmployee : Employee
{
    public float HourlyRate;
    public new void PrintFullName()
    {
        base.PrintFullName();
        Console.WriteLine(FirstName + " " + LastName + " - Contractor");
    }
}

public class Program
{
    public static void Main()
    {
        //FullTimeEmployee FTE = new FullTimeEmployee();
        //FTE.FirstName = "Ahmad";
        //FTE.LastName = "Bin Abdul Jabbar.";
        //FTE.Email = "ahmad@gmail.com";
        //FTE.YearlySalary = 50000;   
        //FTE.PrintFullName();

        //PartTimeEmployee PTE = new PartTimeEmployee();
        //PTE.FirstName = "Ali";
        //PTE.LastName = "Bin Abdul Jabbar.";
        //PTE.Email = "ali@gmail.com";
        //PTE.HourlyRate = 20;
        ////PTE.PrintFullName();
        //((Employee)PTE).PrintFullName();

        Employee emp = new PartTimeEmployee();
        emp.FirstName = "Waleed";
        emp.LastName = "Bin Abdul Jabbar.";
        emp.Email = "ahmad@gmail.com";
        //emp.HourlyRate = 25;  
        emp.PrintFullName();

        //PartTimeEmployee emp = new Employee();
        //emp.FirstName = "Waleed";
        //emp.LastName = "Bin Abdul Jabbar.";
        //emp.Email = "ahmad@gmail.com";
        //emp.PrintFullName();

    }
}