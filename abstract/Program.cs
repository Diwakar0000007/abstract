enum EmployeeType
{
    Manager,
    Devs,
    Designer

}
//struct for employee
struct Employee
{
    public int Id;//feild
    public string Name;
}
interface Ipayment
{
    public void pay();

}
// abstract class
abstract class Person
{
    public abstract void work();
}
//Derived Class
class Developer : Person, Ipayment
{
    public void pay()
    {
        Console.WriteLine("Salary paid Rs 50K");
    }


    public override void work()
    {
        Console.WriteLine("Developer is writing Code");
    }
}
//sealed class
public sealed class Company
{ 
    public void show()
    {
        Console.WriteLine("This is sealed class");
    }
}

class Program
{
    public static void Main()
    {
        Employee employee;
        employee.Id = 101;
        employee.Name = "Tarun";

        Console.WriteLine($"Employee Id is {employee.Id}and Name is {employee.Name}");

        //enum
        EmployeeType employeeType = EmployeeType.Devs;
        Console.WriteLine("Employee Type :" + employeeType);

        //abstract+Interface
        Developer dev = new Developer();
        dev.work();
        dev.pay();

        //sealed class
        Company company = new Company();
        company.show();
        Console.WriteLine("Program has been terminated");




    }
}
