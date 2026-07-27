using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EFCoreProject.Models;
[PrimaryKey(nameof(EmployeeId ), nameof(DependentName ))]
public class Dependent
{
    public int DependentId { get; set; }
    
    public string DependentName { get; set; }
    
    public string DependentSex { get; set; }
    
    public int DependentBirthdate { get; set; }
    
    public string DependentRelationship { get; set; }
    
    [ForeignKey("emp")] 
    
    public int EmployeeId { get; set; }
    
    public Employee emp { get;set; }
    
}