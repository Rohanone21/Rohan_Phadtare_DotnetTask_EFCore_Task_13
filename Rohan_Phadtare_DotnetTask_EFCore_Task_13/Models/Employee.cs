using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Rohan_Phadtare_DotnetTask_EFCore_Task_13.Models
{
    public class Employee
    {
        


        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int EmployeeId { get; set; } 

        [Required]
        [StringLength(100)]
        public string EmployeeName { get; set; }

        [ForeignKey("Department")]

        public int DepartmentId { get; set; }

        [JsonIgnore]
        public virtual Department? Department { get; set; }
    }
}
