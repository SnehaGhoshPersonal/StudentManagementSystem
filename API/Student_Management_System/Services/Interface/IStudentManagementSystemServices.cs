using Student_Management_System.Models.Domain;
using System.Threading.Tasks;

namespace Student_Management_System.Services.Interface
{
    public interface IStudentManagementSystemServices
    {
        Task<List<Student>> GetAllStudents();
        Task<Student> AddNewStudent(Student student);
        Task<Student> UpdateStudent(Guid Id, Student student);
        Task<bool> DeleteStudent(Guid Id);
    }
}
