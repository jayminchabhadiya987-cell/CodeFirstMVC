using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Student Name is required.")]
        [ValidateNever]
        public string ?StudentName { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [ValidateNever]
        public Department Department { get; set; }

        [Required]
        public DateTime JoinDate { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [ValidateNever]
        public ICollection<StudentDegree> StudentDegrees { get; set; }
    }
}
