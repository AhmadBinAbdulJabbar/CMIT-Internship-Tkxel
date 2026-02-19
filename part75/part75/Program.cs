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


            //List<Customer> listCustomers = new List<Customer>();
            //listCustomers.Add(customer1);
            //listCustomers.Add(customer2);
            //listCustomers.Add(customer3);


            // Contains
            //if (listCustomers.Contains(customer3))
            //{
            //    Console.WriteLine("Customer3 exits in the list.");
            //}
            //else
            //{
            //    Console.WriteLine("Customer does not found exits in the list.");
            //}


            // Exists
            //if (listCustomers.Exists(cust => cust.Name.StartsWith("B")))
            //{
            //    Console.WriteLine($"Customer exits in whos name starts with B. {customer3.Name}");
            //}
            //else
            //{
            //    Console.WriteLine("Customer does not found exits in the list.");

            //}


            // Find
            //Customer c = listCustomers.Find(cust => cust.Salary > 5000
            //Console.WriteLine($"Customer found with salary greater than 5000. {c.Name}");


            // FindLast
            //Customer c = listCustomers.FindLast(cust => cust.Salary > 5000
            //Console.WriteLine($"Customer found with salary greater than 5000. {c.Name}");


            // FindAll
            //List<Customer> listCustomers2 = listCustomers.FindAll(cust => cust.Salary > 5000);
            //foreach (Customer cust in listCustomers2)
            //{
            //    Console.WriteLine($"Customer found with salary greater than 5000. {cust.Name}");

            //}

            //int index = listCustomers.FindIndex(cust => cust.Salary > 5000);
            //Console.WriteLine("Index = " + index);


            //int index = listCustomers.FindIndex(2, cust => cust.Salary > 5000);
            //Console.WriteLine("Index = " + index);

            //int index = listCustomers.FindLastIndex(2, cust => cust.Salary > 5000);
            //Console.WriteLine("Index = " + index); 


            // array to list
            //Customer[] customerArray = new Customer[3];
            //customerArray[0] = customer1;
            //customerArray[1] = customer2;
            //customerArray[2] = customer3;

            //List<Customer> listCustomers = customerArray.ToList();
            //foreach (Customer cust in listCustomers)
            //{
            //    Console.WriteLine($"ID = {cust.ID}, Name = {cust.Name}, salary = {cust.Salary} ");
            //}


            // list to array
            List<Customer> listCustomers = new List<Customer>();
            listCustomers.Add(customer1);
            listCustomers.Add(customer2);
            listCustomers.Add(customer3);
            foreach (Customer cust in listCustomers)
            {
                Console.WriteLine($"ID = {cust.ID}, Name = {cust.Name}, salary = {cust.Salary} ");
            }

            // list to dictionary
            Dictionary<int, Customer> dictionary = listCustomers.ToDictionary(cust => cust.ID);
            foreach (KeyValuePair<int, Customer> kvp in dictionary)
            {
                Console.WriteLine($"Key = {kvp.Key}, Value = {kvp.Value.Name} ");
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