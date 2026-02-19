
namespace AssemblyOne
{
    public class AssemblyOneClass
    {
        internal int ID = 101;
    }

    public class AssemblyOneClass2
    {
        public void SampleMethod()
        {
            AssemblyOneClass obj = new AssemblyOneClass();
            Console.WriteLine($"ID: {obj.ID}"); // Accessing internal member within the same assembly

        }
    }
}
