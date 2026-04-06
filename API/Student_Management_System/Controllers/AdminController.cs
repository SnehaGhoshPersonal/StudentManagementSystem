using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Student_Management_System.Models;
using Student_Management_System.Models.Domain;
using Student_Management_System.Services.Interface;

namespace Student_Management_System.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAdminServices _service;
        public AdminController(IAdminServices service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> AddNew(Admin admin)
        {
            var newAdmin = await _service.AddNewAdmin(admin);
            return Created("", new ApiResponse<Admin>
            {
                Success = true,
                Message = "Admin created successfully",
                Data = newAdmin
            });
        }
    }
}
