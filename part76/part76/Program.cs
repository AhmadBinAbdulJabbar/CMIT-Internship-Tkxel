using System;
namespace Demo
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer1 = new Customer { ID = 1, Name = "John Doe", Salary = 5000, Type = "RetailCustomer" };
            Customer customer2 = new Customer { ID = 2, Name = "Jane Smith", Salary = 7000 , Type = "RetailCustomer" };
            Customer customer3 = new Customer { ID = 3, Name = "Bob Johnson", Salary = 6500, Type = "RetailCustomer" };
            Customer customer4 = new Customer { ID = 4, Name = "Rob", Salary = 6500, Type = "CorperateCustomer" };
            Customer customer5 = new Customer { ID = 5, Name = "Sam", Salary = 3500, Type = "CorperateCustomer" };


            List<Customer> listCustomers = new List<Customer>();
            listCustomers.Add(customer1);
            listCustomers.Add(customer2);
            listCustomers.Add(customer3);

            List<Customer> listCorperateCustomers = new List<Customer>();
            listCorperateCustomers.Add(customer4);
            listCorperateCustomers.Add(customer5);
            

            //listCustomers.AddRange(listCorperateCustomers);

            //List<Customer> corperate = listCustomers.GetRange(3, 2);
            //foreach (Customer customer in corperate)
            //{
            //    Console.WriteLine($"ID: {customer.ID}, Name: {customer.Name}, Salary: {customer.Salary}, Type: {customer.Type}");
            //}

            //List<Customer> retail = listCustomers.GetRange(0, 3);
            //foreach (Customer customer in retail)
            //{
            //    Console.WriteLine($"ID: {customer.ID}, Name: {customer.Name}, Salary: {customer.Salary}, Type: {customer.Type}");
            //}

            listCustomers.InsertRange(0, listCorperateCustomers);

            //listCustomers.RemoveAt(2);
            //listCustomers.RemoveAll(x => x.Type=="CorperateCustomer");

            listCustomers.RemoveRange(0, 2);

            foreach (Customer c in listCustomers)
            {
                Console.WriteLine($"ID: {c.ID}, Name: {c.Name}, Salary: {c.Salary}, Type: {c.Type}");
            }




        }
    }


    public class Customer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }

        public string Type { get; set; }
    }
};