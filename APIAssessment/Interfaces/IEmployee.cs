using APIAssessment.Models;

namespace APIAssessment.Interfaces
{
    public interface IEmployee
    {
        Task<IEnumerable<Employee>> GetEmployees();
        Task<Employee> GetEmployeeById(int id);
        Task<Employee> AddEmployee(Employee newEmployee);
        Task<Employee> UpdateEmployee(int id, Employee updateEmployee);
        Task<Employee> DeleteEmployee(int id);
    }
}
