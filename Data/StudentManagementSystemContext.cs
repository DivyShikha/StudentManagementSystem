using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class StudentManagementSystemContext : DbContext
    {
        public StudentManagementSystemContext (DbContextOptions<StudentManagementSystemContext> options)
            : base(options)
        {
        }

        public DbSet<StudentManagementSystem.Models.Course> Course { get; set; } = default!;
        public DbSet<StudentManagementSystem.Models.Enrollment> Enrollment { get; set; } = default!;
        public DbSet<StudentManagementSystem.Models.Student> Student { get; set; } = default!;
    }
}
