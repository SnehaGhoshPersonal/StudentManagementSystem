using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Student_Management_System.Models;
using Student_Management_System.Models.Domain;
using Student_Management_System.Services.Interface;

namespace Student_Management_System.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentManagementSystemController : ControllerBase
    {
        private readonly IStudentManagementSystemServices _service;

        public StudentManagementSystemController(IStudentManagementSystemServices service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllStudents();
            return Ok(new ApiResponse<List<Student>>
            {
                Success = true,
                Message = "Students fetched successfully",
                Data = students
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddNew(Student student)
        {
            var newStudent = await _service.AddNewStudent(student);
            return Created("", new ApiResponse<Student>
            {
                Success = true,
                Message = "Student created successfully",
                Data = newStudent
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, Student student)
        {
            var result = await _service.UpdateStudent(id, student);

            if (result == null)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Student not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<Student>
            {
                Success = true,
                Message = "Student updated successfully",
                Data = result
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _service.DeleteStudent(id);

            if (!result)
            {
                return NotFound(new ApiResponse<string>
                {
                    Success = false,
                    Message = "Student not found",
                    Data = null
                });
            }

            return Ok(new ApiResponse<string>
            {
                Success = true,
                Message = "Student deleted successfully",
                Data = null
            });
        }
    }
}
