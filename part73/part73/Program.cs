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



            Dictionary<int, Customer> dictionaryCustomers = new Dictionary<int, Customer>
            {
                { customer1.ID, customer1  },
                { customer2.ID, customer2 },
                { customer3.ID, customer3 }
            };

            Customer cust;
            if (dictionaryCustomers.TryGetValue(111, out cust))
            {
                Console.WriteLine($"Customer found: ID:{cust.ID}, {cust.Name}, Salary: {cust.Salary}");
            }
            else
            {
                Console.WriteLine("Customer not found.");
            }

            //Console.WriteLine("Total Items = " + dictionaryCustomers.Count);
            Console.WriteLine("Number Customers whos salary is greater than 6000 = " + dictionaryCustomers.Count(kvp => kvp.Value.Salary > 6000));

            // removes the customer with ID 2, if we give the ID which is not present in the dictionary, it will not throw an exception, it will simply return false
            dictionaryCustomers.Remove(2);

            // clears the dictionary, it will remove all the items from the dictionary, after this the count of the dictionary will be 0
            dictionaryCustomers.Clear();

            //Customer[] customers = new Customer[3];
            //customers[0] = customer1;
            //customers[1] = customer2;
            //customers[2] = customer3;

            List<Customer> customers = new List<Customer>();
            customers.Add(customer1);
            customers.Add(customer2);
            customers.Add(customer3);

            Dictionary<int, Customer> dict = customers.ToDictionary(cust => cust.ID, cust => cust);

            foreach (var kvp in dict)
            {
                Console.WriteLine($"ID: {kvp.Key}, Name: {kvp.Value.Name}, Salary: {kvp.Value.Salary}");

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