using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.Models.Domain;
using Student_Management_System.Repositories.Interface;

namespace Student_Management_System.Repositories.Implementation
{
    public class StudentManagementSystem:IStudentManagementSystem
    {
        private readonly StudentManagementDbContext _dbContext;
        public StudentManagementSystem(StudentManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<Student>> GetAllAsync()
        {
            return await _dbContext.Students.ToListAsync();
        }

        public async Task<Student> GetByIdAsync(Guid id)
        {
            return await _dbContext.Students.FindAsync(id);
        }
        public async Task<Student> AddAsync(Student student)
        {
            await _dbContext.Students.AddAsync(student);
            await _dbContext.SaveChangesAsync();
            return student;
        }
        public async Task<Student> UpdateAsync(Student student)
        {
            _dbContext.Students.Update(student);
            await _dbContext.SaveChangesAsync();
            return student;
        }
        public async Task<bool> DeleteAsync(Guid Id)
        {
            var student = await _dbContext.Students.FindAsync(Id);
            if(student == null) return false;
            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
