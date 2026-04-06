using Student_Management_System.Models.Domain;
using Student_Management_System.Repositories.Interface;
using Student_Management_System.Services.Interface;

namespace Student_Management_System.Services.Implementation
{
    public class AdminServices: IAdminServices
    {
        private readonly IAdmin _admin;
        private readonly ILogger<StudentManagementSystemServices> _logger;
        public AdminServices(
            IAdmin repository,
            ILogger<StudentManagementSystemServices> logger)
        {
            _admin = repository;
            _logger = logger;
        }
        public async Task<Admin> AddNewAdmin(Admin admin)
        {
            _logger.LogInformation("Adding admin");
            return await _admin.AddAsync(admin);
        }
    }
}
