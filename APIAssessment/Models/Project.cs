using System.ComponentModel.DataAnnotations;

namespace APIAssessment.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required]
        public string Title { get; set; }
        public DateTime Startdate { get; set; }
        public DateTime Enddate { get; set; }

        public ICollection<EmployeeProject> EmployeeProjects { get; set; }
    }
}
