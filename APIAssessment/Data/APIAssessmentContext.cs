using APIAssessment.Models;
using Microsoft.EntityFrameworkCore;

namespace APIAssessment.Data
{
    public class APIAssessmentContext: DbContext

    {
        public APIAssessmentContext(DbContextOptions<APIAssessmentContext> options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<EmployeeProject> EmployeeProjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Department>()
                .HasMany(e => e.Employees)
                .WithOne(d => d.Department)
                .HasForeignKey(e => e.DepartmentId);

            modelBuilder.Entity<EmployeeProject>()
                .HasKey(ep => new {ep.EmployeeId,ep.ProjectId});

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(e => e.Employee)
                .WithMany(p => p.EmployeeProjects)
                .HasForeignKey(k => k.EmployeeId);

            modelBuilder.Entity<EmployeeProject>()
                .HasOne(p => p.Project)
                .WithMany(e => e.EmployeeProjects)
                .HasForeignKey(k => k.ProjectId);
               
        }
    }
}
