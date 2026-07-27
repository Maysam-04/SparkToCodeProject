using System.ComponentModel.DataAnnotations;

namespace EFCoreProject.Models;

public class Project
{
    [Key]
    public int ProjectId { get; set; }
    
    public string ProjectName { get; set; }
    
    public int ProjectNumber { get; set; }
    
    public  string ProjectLocation { get; set; }
    
    public List<Employee> Employees { get; set; }
    
    public List<empProj> empProjs { get; set; }
}