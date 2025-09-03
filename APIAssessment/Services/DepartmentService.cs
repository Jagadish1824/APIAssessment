using APIAssessment.Data;
using APIAssessment.Interfaces;
using APIAssessment.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIAssessment.Services
{
    public class DepartmentService : IDepartment
    {
        private readonly APIAssessmentContext _context;

        public DepartmentService(APIAssessmentContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Department>> GetDepartments()
        {
            return await _context.Departments.Include(d => d.Employees) .ToListAsync();
        }

        public async Task<Department> AddDepartment(Department newDepartment)
        {
            _context.Departments.Add(newDepartment);
            await _context.SaveChangesAsync();

            return await _context.Departments.Include(d => d.Employees).FirstOrDefaultAsync(d => d.DepartmentId == newDepartment.DepartmentId);
        }

        public async Task<Department> UpdateDepartment(int id, Department updateDepartment)
        {
            var existingDepartment = await _context.Departments.Include(d => d.Employees).FirstOrDefaultAsync(d => d.DepartmentId == id);

            if (existingDepartment == null)
            {
                return null;
            }

            existingDepartment.Name = updateDepartment.Name;
            existingDepartment.Location = updateDepartment.Location;

            await _context.SaveChangesAsync();
            return existingDepartment;
        }

    }
}
