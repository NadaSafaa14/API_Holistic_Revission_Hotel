using ApiExam8.Models;
using ApiExam8.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiExam8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffsController : ControllerBase
    {
        protected readonly IStaffRepo repo;
        protected readonly IGenericRepo<Department> dept_repo;

        public StaffsController(IStaffRepo repo , IGenericRepo<Department> dept_repo)
        {
            this.repo = repo;
            this.dept_repo = dept_repo;
        }

        [HttpPost]
        public async Task<IActionResult> AddStaff(AddStaffDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("data is null");
            }

            if (dto.DepartmentId <= 0)
            {
                return BadRequest("Department ID not valid");
            }

            Department department = await dept_repo.GetById(dto.DepartmentId);

            if (department == null)
            {
                return BadRequest("Department not found");
            }

            Staff staff = new Staff
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone ,
                DepartmentId = dto.DepartmentId
            };

            await repo.Add(staff);
            await repo.Save();
            return Ok("Staff Added Successfully");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await repo.GetStaffByIdWithDept(id);

            if (staff == null)
            {
                return NotFound("staff not found");
            }

            var dto = new
            {
                staff.Id ,
                staff.Name,
                staff.Email,
                staff.Phone,
                Department = new
                {
                    staff.Department.Id,
                    staff.Department.Name,
                    staff.Department.Description
                }
            };

            return Ok(dto);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var staff = await repo.GetAll();
            return Ok(staff);
        }
    }
}
