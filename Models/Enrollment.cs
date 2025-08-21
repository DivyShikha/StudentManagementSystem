using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Enrollment
    {
        [Key] public int EnrolmentId { get; set; }

        [Required] public int StudentId { get; set; }

        [Required] public int CourseId { get; set; }

        public virtual Course? Course { get; set; }  

        public virtual Student? Student { get; set; }    

    }
}
