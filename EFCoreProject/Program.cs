using EFCoreProject.Models;

namespace EFCoreProject;

public class Program
{
    static void Main(string[] args)
    {
        ProjectContext context = new ProjectContext(); 
        /*Employee e1 = new Employee();
        e1.EmpFirstName = "Sami";
        e1.EmployeeLastName = "Al Harthi";
        e1.EmployeeSalary = 200;
        e1.EmployeeAddress = "Muscat";
        e1.EmployeeAge = 25;
        e1.EmployeeMinit = "S";
        e1.EmployeeSex = "Male";
        e1.Employeessn = 1526;
        context.Employees.Add(e1); 
        context.SaveChanges();*/

        //////// Cae1 Add employee////////
        /*Console.WriteLine("Register employee");
        
        Employee e1 = new Employee();
        
        Console.WriteLine("enter name");
        e1.EmpFirstName= Console.ReadLine();
        
        Console.WriteLine("enter last name");
        e1.EmployeeLastName= Console.ReadLine();
        
        Console.WriteLine("enter age");
        e1.EmployeeAge= int.Parse(Console.ReadLine());
        
        Console.WriteLine("enter salary");
        e1.EmployeeSalary=double.Parse(Console.ReadLine());
        
        Console.WriteLine("enter the sex");
        e1.EmployeeSex= Console.ReadLine();
        
        Console.WriteLine("enter minit");
        e1.EmployeeMinit= Console.ReadLine();
        
        Console.WriteLine("enter Address");
        e1.EmployeeAddress=Console.ReadLine();
        
        Console.WriteLine("enter SSN");
        e1.Employeessn=int.Parse(Console.ReadLine());
        context.Employees.Add(e1);
        context.SaveChanges();*/
        
        
        //////// Cae2 Delete employee////////
        Console.WriteLine("enter employeeId to delete");
        int id =int.Parse(Console.ReadLine()); 
        
        Employee employee = context.Employees.FirstOrDefault(e => e.EmployeeId == id);
        if (employee == null)
        {
            Console.WriteLine("Employee not found");
        }
        else
        {
            context.Employees.Remove(employee);
            context.SaveChanges();
        }
    }
}