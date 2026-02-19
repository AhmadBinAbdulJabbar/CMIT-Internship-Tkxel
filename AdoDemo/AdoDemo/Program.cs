using System;
namespace AdoDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer();
            customer.FirstName = "John";
            customer.LastName = "Smith";
            Console.WriteLine(customer.GetFullName());


            PartialCustomer partialCustomer = new PartialCustomer();
            partialCustomer.FirstName = "Jane";
            partialCustomer.LastName = "Doe";
            Console.WriteLine(partialCustomer.GetFullName());
        }
    }
}