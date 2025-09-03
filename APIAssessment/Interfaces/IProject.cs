using APIAssessment.Models;

namespace APIAssessment.Interfaces
{
    public interface IProject
    {
        Task<IEnumerable<Project>> GetProjects();
        Task<Project>AddProject(Project newProject);
    }
}
