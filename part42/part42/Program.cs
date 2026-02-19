using System;
using System.IO;
using System.Runtime.Serialization;

public class CustomExceptionDemo
{
    public static void Main()
    {
        //throw new FileNotFoundException("File XYZ is not found");
        //throw new UserAlreadyLoggedInException();
        try
        {
            throw new UserAlreadyLoggedInException("User is logged in - no duplicate sessions allowed");
        }
        catch(UserAlreadyLoggedInException ex)
        {
            Console.WriteLine(ex.Message);
        }
        
}

public class UserAlreadyLoggedInException : Exception
{
    public UserAlreadyLoggedInException() : base() { }
    public UserAlreadyLoggedInException(string message) : base(message)
    { }


    public UserAlreadyLoggedInException(string message, Exception innerException) 
        : base(message, innerException) 
    { }

    public UserAlreadyLoggedInException(SerializationInfo info, StreamingContext context) 
        : base(info, context) 
    { }


}

