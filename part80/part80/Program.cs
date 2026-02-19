using System;
using System.Collections.ObjectModel;
namespace Part78
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer1 = new Customer()
            {
                ID = 101,
                Name = "John Doe",
                Salary = 5000
            };
            Customer customer2 = new Customer()
            {
                ID = 102,
                Name = "Jane Smith",
                Salary = 6000
            };
            Customer customer3 = new Customer()
            {
                ID = 103,
                Name = "Bob Johnson",
                Salary = 5500
            };

            List<Customer> listCustomer = new List<Customer>(100);
            listCustomer.Add(customer1);
            listCustomer.Add(customer2);    
            listCustomer.Add(customer3);
            
            Console.WriteLine("are all the customers have salary greater than 3000? " + listCustomer.TrueForAll(x => x.Salary > 3000));

            ReadOnlyCollection<Customer> readOnlyCustomers = listCustomer.AsReadOnly();
            Console.WriteLine("Items = " + readOnlyCustomers.Count);

            Console.WriteLine("Capacity before trimming = " + listCustomer.Capacity);
            listCustomer.TrimExcess();
            Console.WriteLine("Capacity after trimming = " + listCustomer.Capacity);



        }
    }

    public class Customer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }

    }



}