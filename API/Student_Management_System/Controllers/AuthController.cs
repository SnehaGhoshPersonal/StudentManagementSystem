using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Student_Management_System.Data;
using Student_Management_System.Models;
using Student_Management_System.Services.Interface;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly StudentManagementDbContext _dbContext;

    public AuthController(ITokenService tokenService, StudentManagementDbContext dbContext)
    {
        _tokenService = tokenService;
        _dbContext = dbContext;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        //if (request.Username == "admin" && request.Password == "password")
        //{
        //    var token = _tokenService.GenerateToken(request.Username);
        //    return Ok(new { Token = token });
        //}

        //return Unauthorized();
        var admin = _dbContext.Admins
        .FirstOrDefault(x => x.Username == request.Username
                          && x.Password == request.Password);

        if (admin == null)
            return Unauthorized("Invalid username or password");

        var token = _tokenService.GenerateToken(admin.Username);

        return Ok(new { Token = token });
    }
}