using System;
using System.Runtime.CompilerServices;
using System.Reflection;

namespace Pragim
{
    public class  MainClass
    {
        private static void Main()
        {
            //this is early bindly
            //Customer C1 = new Customer();
            //string fullName = C1.GetFullName("John", "Smith");
            //Console.WriteLine($"Full Name: {fullName}");


            Assembly executingAssembly = Assembly.GetExecutingAssembly();
            Type customerType = executingAssembly.GetType("Pragim.Customer");

            //this is late bindly
            object customerInstance = Activator.CreateInstance(customerType);
            MethodInfo getFullNameMethod = customerType.GetMethod("GetFullName");

            string[] parameters = new string[2];
            parameters[0] = "John";
            parameters[1] = "Smith";

            string fullname = (string)getFullNameMethod.Invoke(customerInstance, parameters);
            Console.WriteLine($"Full Name: {fullname}"); 
        }
    }

    public class Customer()
    {
        public string GetFullName(string FirstName, string LastName)
        {
            return FirstName + " " + LastName;
        }
    }
}