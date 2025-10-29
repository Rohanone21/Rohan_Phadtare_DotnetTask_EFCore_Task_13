using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Rohan_Phadtare_DotnetTask_EFCore_Task_13.Models
{
    public class Department
    {
       


        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        public ICollection<Employee> Employees { get; set; }

        public Department()
        {
            Employees = new HashSet<Employee>();

        }
    }
}
