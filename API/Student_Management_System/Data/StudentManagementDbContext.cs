using Microsoft.EntityFrameworkCore;
using Student_Management_System.Models.Domain;

namespace Student_Management_System.Data
{
    public class StudentManagementDbContext:DbContext
    {
        public StudentManagementDbContext(DbContextOptions<StudentManagementDbContext> options) : base(options)
        {
        }
        public DbSet<Student> Students{ get;set; }
        public DbSet<Admin> Admins{ get;set; }
    }
}
