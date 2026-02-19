using System;
using System.Reflection;
namespace Pragim
{
    public class MainClass
    {
        private static void Main()
        {
            Customer C1 = new Customer();
            Type T = C1.GetType();


            //Type T = Type.GetType("Pragim.Customer");
            //Type T = typeof(Customer);
            Console.WriteLine("Full Name = {0}", T.FullName);
            Console.WriteLine("just the class name = {0}", T.Name);
            Console.WriteLine("Just the namespace = {0}", T.Namespace);

            Console.WriteLine("Properties in customer");
            PropertyInfo[] properties = T.GetProperties();
            foreach (PropertyInfo property in properties)
            {
                //Console.WriteLine(property.Name);
                //Console.WriteLine(property.PropertyType.Name);
                Console.WriteLine(property.PropertyType.Name + " " + property.Name);
            }

            Console.WriteLine("\nOnly String types\n");
            foreach (PropertyInfo property in properties)
            {
                // What goes here?
                if (property.PropertyType == typeof(String))
                {
                    Console.WriteLine(property.Name);
                }
            }

            Console.WriteLine("\n\nMethods in customer class\n\n");
            MethodInfo[] methods = T.GetMethods();
            foreach (MethodInfo method in methods)
            {
                //every type in .net inherties from system.object
                //System.object has these four methods gettype, gethashcode, toString, Equals
                Console.WriteLine(method.ReturnType.Name + " " + method.Name);
            }

            Console.WriteLine("\n\nConstructors in customer class\n\n");
            ConstructorInfo[] constructors = T.GetConstructors();
            foreach (ConstructorInfo constructor in constructors)
            {
                //every type in .net inherties from system.object
                //System.object has these four methods gettype, gethashcode, toString, Equals
                Console.WriteLine(constructor.ToString());
            }
        }
    }


    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Customer(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public Customer()
        {
            this.Id = -1;
            this.Name = string.Empty;
        }

        public void PrintID()
        {
            Console.WriteLine("ID = {0}", this.Id);

        }

        public void PrintName()
        {
            Console.WriteLine("Name = {0}", this.Name);
        }


    }


}