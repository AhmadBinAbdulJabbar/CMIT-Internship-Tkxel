using System;
using System.Collections.Generic;
using System.Text;

namespace part63
{
    public partial class SampleClassClass
    {
        partial void SamplePartialMethod();

        public void PublicMethod()
        {
            Console.WriteLine("PublicMethod Invoked");
            SamplePartialMethod();
        }


    }
}
