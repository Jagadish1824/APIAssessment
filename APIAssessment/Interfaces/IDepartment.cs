using APIAssessment.Models;

namespace APIAssessment.Interfaces
{
    public interface IDepartment
    {
        Task<IEnumerable<Department>> GetDepartments();
        Task<Department>AddDepartment(Department newDepartment);
        Task<Department>UpdateDepartment(int id,Department updateDepartment);

    }
}
