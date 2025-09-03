using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIAssessment.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Location { get; set; }

        [ForeignKey("Employee")]
        public int ManagerId { get; set; }
      

        public ICollection<Employee> Employees { get; set; }
    }
}
