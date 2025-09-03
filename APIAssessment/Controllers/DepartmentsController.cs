using APIAssessment.Interfaces;
using APIAssessment.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace APIAssessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartment _department;

        public DepartmentsController(IDepartment department)
        {
            _department = department;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await _department.GetDepartments();
            return Ok(departments);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Department newDepartment)
        {
            var department = await _department.AddDepartment(newDepartment);
            return Ok(department);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Department newDepartment)
        {
            var department = await _department.UpdateDepartment(id, newDepartment);
            if (department == null)
            {
                return NotFound();
            }
            return Ok(department);
        }
    }
}
