// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;

//using ProjectA.TeamA;
//using ProjectA.TeamB;

//using PATA = ProjectA.TeamA;
//using PATB = ProjectA.TeamB;

//using System.Collections;
//using System.Configuration;

//using PATA = ProjectA.TeamA;

using ProjectA.TeamA;
using PATB = ProjectA.TeamB;

class Program
{
    public static void Main()
    {
        //Console.WriteLine("Hello, World!");
        //ProjectA.TeamA.ClassA.Print();
        //ProjectA.TeamB.ClassB.Print();
        //ClassA.Print();
        //ClassB.Print();

        //ProjectA.TeamA.ClassA.Print();
        //ProjectA.TeamB.ClassA.Print();

        //PATA.ClassA.Print();
        //PATB.ClassA.Print();

        //ClassA.Print();
        //PATA.ClassA.Print();

        //after referencing both namespaces directly
        //ClassA.Print(); // error: ambiguous reference
        ProjectA.TeamA.ClassA.Print(); // so use the fully qualified name for TeamB or alias
        PATB.ClassA.Print();



    }
}

//namespace ProjectA
//{
//    namespace TeamA
//    {
//        class ClassA
//        {
//            public static void Print()
//            {
//                Console.WriteLine("Team A Print Method");
//            }
//        }
//    }

//    namespace TeamB
//    {
//        class ClassA
//        {
//            public static void Print()
//            {
//                Console.WriteLine("Team B Print Method");
//            }

//        }
//    }
//}


