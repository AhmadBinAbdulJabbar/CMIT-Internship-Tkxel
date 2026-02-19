using System;

public class Enums
{
    public static void Main()
    {
        //short[] Values = (short[])Enum.GetValues(typeof(Gender));

        //foreach(short value in Values)
        //{
        //    Console.WriteLine(value);
        //}

        //string[] Names = (string[])Enum.GetNames(typeof(Gender));

        //foreach(string name in Names)
        //{
        //    Console.WriteLine(name);
        //}


        Gender gender = (Gender)3;
        int Num = (int)Gender.Unknown;

        //Gender gender1 = Season.Winter; // Error
        Gender gender1 = (Gender)Season.Winter; // OK


    }
}
 
public enum Gender : short
{
    Unknown = 1,
    Male = 32767,
    Female = 23,
}

public enum Season
{
    Winter = 1,
    spring = 2,
    Summer = 3,
    Autumn = 4,
}

