using System;
using System.Collections.Generic;

class Program
{
    public static void Main()
    {
        List<Employee> empList = new List<Employee>();
        empList.Add(new Employee() { Id = 1, Name = "John", Salary = 50000, Experience = 3 });
        empList.Add(new Employee() { Id = 2, Name = "Jane", Salary = 60000, Experience = 6 });
        empList.Add(new Employee() { Id = 3, Name = "Jake", Salary = 70000, Experience = 5 });
        empList.Add(new Employee() { Id = 4, Name = "Jill", Salary = 80000, Experience = 2 });

        Employee.PromoteEmployee(empList)

    }
}


class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Salary { get; set; }
    public int Experience { get; set; } 

    public static void PromoteEmployee(List<Employee> employeeList)
    {
        foreach(Employee employee in employeeList)
        {
            if(employee.Experience >= 5)
            {
                Console.WriteLine(employee.Name + " Promoted");
            }
        }

    }


}
