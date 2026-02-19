using System;
namespace Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer1 = new Customer { ID = 1, Name = "John Doe", Salary = 5000 };
            Customer customer2 = new Customer { ID = 2, Name = "Jane Smith", Salary = 7000 };
            Customer customer3 = new Customer { ID = 3, Name = "Bob Johnson", Salary = 6500 };


            List<Customer> listCustomers = new List<Customer>();
            listCustomers.Add(customer1);
            listCustomers.Add(customer2);
            listCustomers.Add(customer3);

            if (listCustomers.Contains(customer3))
                {
                Console.WriteLine("Customer found in the list.");
            }
            else
            {
                Console.WriteLine("Customer not found in the list.");

            }
        }
    }


    public class Customer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
    }
};