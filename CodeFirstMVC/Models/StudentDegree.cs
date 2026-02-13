namespace CodeFirstMVC.Models
{
    public class StudentDegree
    {
        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int DegreeId { get; set; }
        public Degree Degree { get; set; }
    }
}
