using APIAssessment.Data;
using APIAssessment.Interfaces;
using APIAssessment.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIAssessment.Services
{
    public class ProjectService : IProject
    {
        private readonly APIAssessmentContext _context;

        public ProjectService(APIAssessmentContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetProjects()
        {
            return await _context.Projects
                .Include(p => p.EmployeeProjects)           
                    .ThenInclude(ep => ep.Employee)         
                .ToListAsync();
        }
        public async Task<Project> AddProject(Project newProject)
        {
            _context.Projects.Add(newProject);
            await _context.SaveChangesAsync();

            return await _context.Projects.Include(p => p.EmployeeProjects).ThenInclude(ep => ep.Employee).FirstAsync(p => p.ProjectId == newProject.ProjectId);
        }

    }
}
