using System;
using System.Text;
namespace Part60
{
    class Program
    {
        static void Main(string[] args)
        {
            string userString = "C#";
            userString += " Video";
            userString += " Tutorial";
            userString += " for";
            userString += " Beginners";

            Console.WriteLine(userString);


            StringBuilder sb= new StringBuilder("C#");
            sb.Append(" Video");
            sb.Append(" Tutorial");
            sb.Append(" for");
            sb.Append(" Beginners");

            Console.WriteLine(sb.ToString());


            //like this heavy operation is better to use StringBuilder
            string userString1 = string.Empty;
            for (int i = 1; i <= 10000; i++)
            {
                userString1 = 1.ToString() + "";

            }
            Console.WriteLine(userString);
        }
    }
}