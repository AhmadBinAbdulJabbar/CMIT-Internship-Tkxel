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

            //if(!dictionaryCustomers.ContainsKey(customer1.ID))
            //{
            //    dictionaryCustomers.Add(1, new Customer { ID = 1, Name = "John Doe", Salary = 5000 });
            //}

            //if (dictionaryCustomers.ContainsKey(1))
            //{
            //    Customer cust = dictionaryCustomers[1];
            //}


            //Dictionary<int, Customer> Customers = new Dictionary<int, Customer>();
            //Customers.Add(customer1.ID, customer1);
            //Customers.Add(customer2.ID, customer2);
            //Customers.Add(customer3.ID, customer3);

            //Customer customer11 = dictionaryCustomers[1];
            //Console.WriteLine($"ID: {customer11.ID}, Name: {customer11.Name}, Salary: {customer11.Salary}");



            //foreach (var key in dictionaryCustomers.Keys)
            //{
            //    Customer cust = dictionaryCustomers[key];
            //    Console.WriteLine($"ID: {cust.ID}, Name: {cust.Name}, Salary: {cust.Salary}");
            //}


            //foreach (KeyValuePair<int, Customer> customerKeyValuePair in dictionaryCustomers)
            //{
            //    Console.WriteLine($"Key: {customerKeyValuePair.Key}");
            //    Customer cust = customerKeyValuePair.Value;
            //    Console.WriteLine($"ID: {cust.ID}, Name: {cust.Name}, Salary: {cust.Salary}");
            //    Console.WriteLine("------------------------------------------------------------");
            //}


            //foreach(int key in dictionaryCustomers.Keys)
            //{
            //     Console.WriteLine($"Key: {key}");
            //}


            //foreach (Customer cust in dictionaryCustomers.Values)
            //{
            //    Console.WriteLine($"ID: {cust.ID}, Name: {cust.Name}, Salary: {cust.Salary}");
            //}

        }
    }


    public class  Customer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }
    }
};