using System.ComponentModel.DataAnnotations;

namespace CodeFirstMVC.Models
{
    public class Degree
    {
        public int DegreeId { get; set; }
        [StringLength(20)]
        public string DegreeName { get; set; }

        public ICollection<StudentDegree> StudentDegrees { get; set; }
    }
}
