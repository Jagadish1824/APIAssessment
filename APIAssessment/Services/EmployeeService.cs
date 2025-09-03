using APIAssessment.Data;
using APIAssessment.Interfaces;
using APIAssessment.Models;
using Microsoft.EntityFrameworkCore;

namespace APIAssessment.Services
{
    public class EmployeeService:IEmployee
    {
        private readonly APIAssessmentContext _context;

        public EmployeeService(APIAssessmentContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await _context.Employees.ToListAsync();
        }
        public async Task<Employee> GetEmployeeById(int id)
        {
            return await _context.Employees.FirstOrDefaultAsync(e => e.EmployeeId == id);
        }
        public async Task<Employee> AddEmployee(Employee newEmployee)
        {
            _context.Employees.Add(newEmployee);
            await _context.SaveChangesAsync();
            return newEmployee;
        }
        public async Task<Employee> UpdateEmployee(int id, Employee updateEmployee)
        {
            var existingEmployee = await _context.Employees.FindAsync(id);
            if(existingEmployee == null)
            {
                return null;
            }
           existingEmployee.Name = updateEmployee.Name;
           existingEmployee.Email= updateEmployee.Email;
           existingEmployee.Role= updateEmployee.Role;
            await _context.SaveChangesAsync();

            return existingEmployee;
        }
        public async Task<Employee> DeleteEmployee(int id)
        {
            var existingEmployee = await _context.Employees.FindAsync(id);
            if(existingEmployee == null)
            {
                return null;
            }
            _context.Employees.Remove(existingEmployee);
            await _context.SaveChangesAsync();
            return existingEmployee;
        }


    }
}
