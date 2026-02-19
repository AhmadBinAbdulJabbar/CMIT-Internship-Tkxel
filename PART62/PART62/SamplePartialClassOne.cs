using System;
using System.Collections.Generic;
using System.Text;

namespace PART62
{
    internal partial class SamplePartialClass : IEmployee
    {
        public void EmployeeMethod()
        {
            Console.WriteLine("Employee Method");
        }

        public void CustomerMethod()
        {
            Console.WriteLine("Customer Method");
        }
    }
}
