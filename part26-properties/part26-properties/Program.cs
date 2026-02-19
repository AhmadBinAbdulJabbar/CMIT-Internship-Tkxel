using System;

public class Student
{
    private int _id;
    private string _Name;
    private int _passMark = 35;


    public int GetPassMark()
    {
        return this._passMark;
    }


    public void SetName(string Name)
    {
        if(string.IsNullOrEmpty(Name))
        {
            throw new Exception("Name cannot be nullor empty");
        }
        this._Name = Name;
    }

    public string GetName()
    {
        //if(string.IsNullOrEmpty(this._Name))
        //{
        //    return "No Name";
        //}
        //else
        //{
        //    return this._Name;
        //}

        return string.IsNullOrEmpty(this._Name) ? "No Name" : this._Name;


    }

    public void SetId(int Id)
    {
        if(Id <= 0)
        {
            throw new Exception("Student Id cannot be negative");
        }
        this._id = Id;
    }

    public int GetId()
    {
        return this._id;
    }


}

public class Program
{
    public static void Main()
    {
        Student C1 = new Student();
        //C1.ID = -101;
        //C1.Name = null;
        //C1.PassMark = 0;

        //C1.SetId(-101); // error
        C1.SetId(1);
        //C1.SetName(null);

        //Console.WriteLine("ID = {0} && Name = {1} && PassMark = {2}",
        //    C1.ID, C1.Name, C1.PassMark);

        Console.WriteLine("Student Id = {0} and student name is {1}", C1.GetId(), C1.GetName());
        Console.WriteLine("Pass Mark = {0}", C1.GetPassMark());

    }
}


