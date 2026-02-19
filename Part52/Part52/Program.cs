using System;
using System.Collections.Generic;

public class MainClass
{
    public static void Main()
    {
        Calculator.Add(5, 10);
        Calculator.Add(5, 20, 30);
        Calculator.Add(new List<int> { 1, 2, 3, 4, 5 });
    }
}

public class Calculator
{
    [Obsolete("Use Add method with List<int> parameter instead.")]
    //[ObsoleteAttribute("Use Add method with List<int> parameter instead.", true)]
    public static int Add(int FirstNumber, int SecondNumber)
    {
        return FirstNumber + SecondNumber;
    }

    public static int Add(int FirstNumber, int SecondNumber, int ThirdNumber)
    {
        return FirstNumber + SecondNumber + ThirdNumber;
    }

    public static int Add(List<int> Numbers)
    {
        int sum = 0;
        foreach (var number in Numbers)
        {
            sum += number;
        }
        return sum;
    }


}

