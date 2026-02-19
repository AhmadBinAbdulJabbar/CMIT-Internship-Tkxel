using System;
using AssemblyOne;
namespace AssemblyTwo
{
    public class AssemblyTwoClass1
    {
        public void Print()
        {
            AssemblyOneClass A1 = new AssemblyOneClass();
            Console.WriteLine(A1); // Error: 'AssemblyOneClass.ID' is inaccessible due to its protection level
        }
    }
}
