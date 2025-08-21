using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Course
    {
        [Key] 
        public int CourseId { get; set; }

       [Required] public string CourseName { get; set; } 

        public string CreditsDescription { get; set; } 
    }
}
