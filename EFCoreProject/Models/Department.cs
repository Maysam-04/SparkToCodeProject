using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreProject.Models;

public class Department
{
    [Key]
    public  int DepartmentId { get; set; }
    
    public int DepartmentNumber { get; set; }
    
    public  string DepartmentName { get; set; }
    
    //works for 1-M 
    [InverseProperty("D")]
    public List<Employee> Employees { get; set; }
    
    // Manage 
    
    [ForeignKey(("Employee"))]
    
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; }
    
    public DateTime ManageStartDate { get; set; }
}