using Student_Management_System.Models.Domain;
using Student_Management_System.Repositories.Interface;
using Student_Management_System.Services.Interface;

public class StudentManagementSystemServices : IStudentManagementSystemServices
{
    private readonly IStudentManagementSystem _repository;
    private readonly ILogger<StudentManagementSystemServices> _logger;

    public StudentManagementSystemServices(
        IStudentManagementSystem repository,
        ILogger<StudentManagementSystemServices> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<Student>> GetAllStudents()
    {
        _logger.LogInformation("Fetching students");
        return await _repository.GetAllAsync();
    }

    public async Task<Student> AddNewStudent(Student student)
    {
        _logger.LogInformation("Adding student");
        student.CreatedDate = DateTime.Now;
        return await _repository.AddAsync(student);
    }

    public async Task<Student> UpdateStudent(Guid id, Student student)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return null;

        existing.Name = student.Name;
        existing.Email = student.Email;
        existing.Age = student.Age;
        existing.Course = student.Course;
        existing.CreatedDate = student.CreatedDate;

        return await _repository.UpdateAsync(existing);
    }

    public async Task<bool> DeleteStudent(Guid id)
    {
        _logger.LogInformation("Deleting student");
        return await _repository.DeleteAsync(id);
    }
}