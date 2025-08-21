using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }   // Non-nullable PK

        [Required]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string? Email { get; set; }   // Email can be optional

        [Required]
        public string Address { get; set; } = string.Empty;
    }
}
