using System;
namespace part57
{
    public class Program
    {
        private static void Main()
        {
            int Number = 10;
            Console.WriteLine($"The number is {Number.ToString()}");

            Customer C1 = new Customer();
            C1.FirstName = "John";
            C1.LastName = "Doe";

            //Console.WriteLine(C1.ToString());
            Console.WriteLine(Convert.ToString(C1));

        }
    }

    public class Customer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public override string ToString()
        {
            return $"{this.LastName}, {this.FirstName}";
        }
    }
}