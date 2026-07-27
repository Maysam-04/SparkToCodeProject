using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreProject.Models;

public class Employee
{
    [Key]
    public int EmployeeId { get; set; }
    
    public int  Employeessn { get; set; }
    
    public string EmpFirstName { get; set; }
    
    public string EmployeeLastName { get; set; }
    
    public string EmployeeMinit { get; set; }
    
    public string EmployeeSex { get; set; }
    
    public int EmployeeAge { get; set; }
    
    public double EmployeeSalary { get; set; }
    
    public string EmployeeAddress { get; set; }
    
    // works for 1-M
    [ForeignKey("D")]
    public int DepartmentID{ get; set; }
    public Department D{get;set;}
    
    //manage
    [InverseProperty("Employee")]
    public Department MnagedDepart { get; set; }
    
    //dependent 1-1
    public Dependent Dependent{get;set;}
    
    // works on M-M
    
    public List<Project> Projects { get; set; }
    
    public List<empProj> empProjs { get; set; }
    
    // Supervision
    [InverseProperty("supervisor")]
    public List<Employee> supervisees { get; set; }
    
    [ForeignKey("Supervisor")]
    public int SupervisorId { get; set; }
    public Employee Supervisor { get; set; } 
    
}