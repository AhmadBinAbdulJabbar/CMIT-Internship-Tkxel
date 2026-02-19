using System;

namespace PART62
{

    static class Program
    {
        static void Main(string[] args)
        {
            SamplePartialClass obj = new SamplePartialClass();
            obj.EmployeeMethod(); 
        }
    }

    //public class Employee
    //{
    //}
    //public class Sample
    //{
    //    public void GetData()
    //    {
    //        Console.WriteLine("Base Class Method");
    //    }
    //}

   public interface IEmployee
    {
        void EmployeeMethod();
    }

    public interface ICustomer
    {
        void CustomerMethod();
    }

}