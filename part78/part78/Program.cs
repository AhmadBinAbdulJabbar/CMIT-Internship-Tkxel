using System;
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


            List<Customer> listCustomers = new List<Customer>() { customer1, customer2, customer3 };
            Console.WriteLine("Before sorting:");
            foreach (Customer customer in listCustomers)
            {
                Console.WriteLine($"ID: {customer.ID}, Name: {customer.Name}, Salary: {customer.Salary}");
            }


            listCustomers.Sort();

            Console.WriteLine("\nAfter sorting:");
            foreach (Customer customer in listCustomers)
            {
                Console.WriteLine($"ID: {customer.ID}, Name: {customer.Name}, Salary: {customer.Salary}");
            }

            listCustomers.Reverse();
            Console.WriteLine("\nAfter reversing:");
            foreach (Customer customer in listCustomers)
            {
                Console.WriteLine($"ID: {customer.ID}, Name: {customer.Name}, Salary: {customer.Salary}");
            }

            SortByName sortByName = new SortByName();
            listCustomers.Sort(sortByName);
            Console.WriteLine("\nAfter sorting by name:");
            foreach (Customer customer in listCustomers)
            {
                Console.WriteLine($"ID: {customer.ID}, Name: {customer.Name}, Salary: {customer.Salary}");
            }


        }
    }

    public class SortByName : IComparer<Customer>
    {
        public int Compare(Customer x, Customer y)
        {
            return x.Name.CompareTo(y.Name);
        }
    }

    public class Customer: IComparable<Customer>
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Salary { get; set; }

        public int CompareTo(Customer other)
        {
            //if (this.Salary > other.Salary)
            //{
            //    return 1;
            //}
            //else if (this.Salary < other.Salary)
            //{
            //    return -1;
            //}
            //else
            //{
            //    return 0;
            //}

            return this.Salary.CompareTo(other.Salary);
        }

    }



}