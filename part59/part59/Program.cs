using System;
using System.Runtime.CompilerServices;
namespace Part59
{
    class Program
    {
        static void Main(string[] args)
        {
            //Customer C1 = new Customer();
            //C1.Name = "John";

            //string str = C1.ToString();

            Customer C1 = null;
            string str = Convert.ToString(C1);
            Console.WriteLine(str);

            Customer C2 = null;
            string str1 = C2.ToString();
            Console.WriteLine(str1);
        }
    }


    public class Customer
    {
        public string Name { get; set; }

    }
}