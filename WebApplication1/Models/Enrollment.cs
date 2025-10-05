namespace WebApplication1.Models
{
    using System.ComponentModel.DataAnnotations;
    using Enums.Grades;

    public class Enrollment
    {
        public int EnrollmentID { get; set; }
        public int CourseID { get; set; }
        public int StudentID { get; set; }
        [DisplayFormat(NullDisplayText = "No grade")]
        public Grades? Grade { get; set; }

        public Course Course { get; set; }
        public Student Student { get; set; }
    }
}