using Student_Management_System.Models.Domain;

namespace Student_Management_System.Repositories.Interface
{
    public interface IAdmin
    {
        Task<Admin> AddAsync(Admin admin);
    }
}
