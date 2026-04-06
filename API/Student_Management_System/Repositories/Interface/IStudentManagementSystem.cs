using Student_Management_System.Models.Domain;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Student_Management_System.Repositories.Interface
{
    public interface IStudentManagementSystem
    {
        Task<List<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(Guid id);
        Task<Student> AddAsync(Student student);
        Task<Student> UpdateAsync(Student student);
        Task<bool> DeleteAsync(Guid Id);

    }
}
