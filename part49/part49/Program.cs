using System;

public class Customer
{
    //private int _id;
    //public int ID
    //{
    //    get
    //    {
    //        return _id;
    //    }
    //    set
    //    {
    //        _id = value;
    //    }
    //}

    protected int ID;


}


public class CorporateCustomer : Customer
{ 

    private void PrintID()
    {
        CorporateCustomer CC = new CorporateCustomer();
        CC.ID = 101;

        base.ID = 102;
        this.ID = 103;
        //Console.WriteLine(ID);
    }
}


    public class MainClass
{
    private static void Main()
    {
        Customer C1 = new Customer();
        //Console.WriteLine(C1._id);    
        Console.WriteLine(C1.ID);    
    }
}