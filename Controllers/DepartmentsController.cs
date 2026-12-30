using ApiExam8.Models;
using ApiExam8.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiExam8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        protected readonly IGenericRepo<Department> repo;

        public DepartmentsController(IGenericRepo<Department> repo)
        {
            this.repo = repo;
        }

        [HttpPost]
        public async Task<IActionResult> AddDepartment(AddDepartmentDTO dto)
        {
            if(dto == null)
            {
                return BadRequest("data is null");
            }

            Department department = new Department
            {
                Name = dto.Name ,
                Description = dto.Description
            };

            await repo.Add(department);
            await repo.Save();
            return Ok("Department Added Successfully");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var departments = await repo.GetAll();
            return Ok(departments);
        }
    }
}
