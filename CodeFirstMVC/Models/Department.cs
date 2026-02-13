using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }
        [StringLength(100)]
        public string DepartmentName { get; set; }

        public ICollection<Student> Students { get; set; }
    }
}
