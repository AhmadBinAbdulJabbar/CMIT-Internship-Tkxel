using System;
namespace Part58
{
    class Program
    {
        static void Main()
{
            //int i = 10;
            //int j = 10;

            //Console.WriteLine(i == j);
            //Console.WriteLine(i.Equals(j));

            //Direction direction1 = Direction.East;
            //Direction direction2 = Direction.West;

            //Console.WriteLine(direction1 == direction2);
            //Console.WriteLine(direction1.Equals(direction2));

            //Customer C1 = new Customer();
            //C1.FirstName = "John";
            //C1.LastName = "Smith";

            //Customer C2 = C1;

            //Console.WriteLine(C1.FirstName == C2.FirstName);
            //Console.WriteLine(C1 == C2);
            //Console.WriteLine(C1.Equals(C2));

            Customer C1 = new Customer();
            C1.FirstName = "John";
            C1.LastName = "Smith";

            Customer C2 = new Customer();
            C2.FirstName = "John";
            C2.LastName = "Smith";

            Console.WriteLine(C1.FirstName == C2.FirstName);
            Console.WriteLine(C1 == C2); // reference equality
            Console.WriteLine(C1.Equals(C2)); // value equality // by default, this also checks reference equality unless overridden in the Customer class

        }
    }


    public enum Direction
    {
        East = 1,
        West = 2,
        North = 3,
        South = 4,
    }

    public class Customer
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public override bool Equals(object? obj)
        {
            //return base.Equals(obj);
            if (obj == null)
            {
                return false;
            }

            if(!(obj is Customer))
            {
                return false;
            }

            return this.FirstName == ((Customer)obj).FirstName && this.LastName == ((Customer)obj).LastName;
        }

        override public int GetHashCode()
        {
            return this.FirstName.GetHashCode() ^ this.LastName.GetHashCode();
        }

    }



}