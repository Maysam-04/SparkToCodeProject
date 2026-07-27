using EFCoreProject.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreProject;

public class ProjectContext:DbContext
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Dependent> Dependents { get; set; }
    public DbSet<DeptLocations> DeptLocations { get; set; }
    public DbSet<empProj> EmpProjs  { get; set; }
    
    
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var password = Environment.GetEnvironmentVariable("SQL_PASSWORD");

        options.UseSqlServer(
            $"Server=localhost,1433;Database=EFCoreProjectDB;User Id=sa;Password={password};TrustServerCertificate=True;"
        );
    }
}
