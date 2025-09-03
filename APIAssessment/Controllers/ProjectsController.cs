using APIAssessment.Interfaces;
using APIAssessment.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace APIAssessment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IProject _project;

        public ProjectsController(IProject project)
        {
            _project = project;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var projects = await _project.GetProjects();
            return Ok(projects);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Project newProject)
        {
            var project = await _project.AddProject(newProject);
            return CreatedAtAction(nameof(Add), new { id = project.ProjectId }, project);
        }
    }
}
