using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.Models.Domain;
using Student_Management_System.Repositories.Interface;

namespace Student_Management_System.Repositories.Implementation
{
    public class AdminRepository:IAdmin
    {
        private readonly StudentManagementDbContext _dbContext;
        public AdminRepository(StudentManagementDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Admin> AddAsync(Admin admin)
        {
            _dbContext.Admins.Add(admin);
            await _dbContext.SaveChangesAsync();
            return admin;
        }
    }
}
