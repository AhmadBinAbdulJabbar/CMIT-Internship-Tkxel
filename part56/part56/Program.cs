namespace Pragim
{
    public class MainClass
    {
        private static void Main()
        {
            //bool Equal = Calculator.AreEqual(1, 2);
            //bool Equal = Calculator.AreEqual("1", "1");
            //bool Equal = Calculator.AreEqual(10, "AB");
            //bool Equal = Calculator.AreEqual<string>("10", 10);
            //bool Equal = Calculator.AreEqual<int>(10, 10);
            bool Equal = Calculator<int>.AreEqual(10, 10);

            if (Equal)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not Equal");
            }
        }

    }

    //public class  Calculator
    //{
    //    //public static bool AreEqual(int a, int b)
    //    //{
    //    //    return a == b;
    //    //}

    //    //public static bool AreEqual(object a, object b)
    //    //{
    //    //    return a == b;
    //    //}


    //    public static bool AreEqual<T>(T a, T b)
    //    {
    //        return a.Equals(b);
    //    }
    //}

    public class Calculator<T>
    {
        public static bool AreEqual(T a, T b)
        {
            return a.Equals(b);
        }
    }
}