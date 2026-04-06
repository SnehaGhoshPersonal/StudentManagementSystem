using Student_Management_System.Models.Domain;

namespace Student_Management_System.Services.Interface
{
    public interface IAdminServices
    {
        Task<Admin> AddNewAdmin(Admin admin);
    }
}
