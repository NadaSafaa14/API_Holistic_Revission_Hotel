using ApiExam8.Models;
using ApiExam8.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiExam8.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestsController : ControllerBase
    {
        protected readonly IGuestRepo guestRepo;
        protected readonly IStaffRepo staffRepo;
        protected readonly IGenericRepo<Department> dept_repo;

        public GuestsController(IGuestRepo guestRepo ,IStaffRepo staffRepo, IGenericRepo<Department> dept_repo)
        {
            this.guestRepo = guestRepo;
            this.staffRepo = staffRepo;
            this.dept_repo = dept_repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var guests = await guestRepo.GetAll();
            return Ok(guests);
        }


        [HttpPost]
        public async Task<IActionResult> AddGuest(AddGuestDTo dto)
        {
            if (dto == null)
            {
                return BadRequest("data is null");
            }

            Guest guest = new Guest
            {
                Name = dto.Name,
                Email = dto.Email
            };

            if (dto.StaffIds != null && dto.StaffIds.Any())
            {
                var staff = await staffRepo.GetStaffByIds(dto.StaffIds);

                if (staff.Count != dto.StaffIds.Distinct().Count())
                {
                    return BadRequest("One or more staff IDs not found");
                }

                guest.Staffs = staff.ToList();
            }

            if (dto.Room != null)
            {
                guest.Room = new Room
                {
                    RoomNumber = dto.Room.RoomNumber,
                    Type = dto.Room.Type
                };
            }

            await guestRepo.Add(guest);
            await guestRepo.Save();

            return Ok("Guest Created Successfully");
        }

        [HttpGet("WithDetails")]
        public async Task<IActionResult> GetAllGuestsWithDetails()
        {
            var guests = await guestRepo.GetGuestsWithStaff();

            if (guests == null)
            {
                return NotFound();
            }

            var dto = guests.Select(g => new
            {
                g.Id ,
                g.Name ,
                g.Email ,
                Staff = g.Staffs.Select(s => new
                {
                    s.Id ,
                    s.Name ,
                    s.Email ,
                    s.Phone ,
                }),
                Room = g.Room != null ? new
                {
                    g.Room.Id ,
                    g.Room.RoomNumber , 
                    g.Room.Type
                } : null
            });

            return Ok(dto);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id , AddGuestDTo dto)
        {
            if (dto == null)
            {
                return BadRequest("data is null");
            }

            var guest = await guestRepo.GetGuestWithStaffAndRoom(id);

            if (guest == null)
            {
                return NotFound("Guest doesn't exist");
            }

            guest.Name = dto.Name;
            guest.Email = dto.Email;

            if (dto.StaffIds.Any())
            {
                var staff = await staffRepo.GetStaffByIds(dto.StaffIds);

                if (staff.Count != dto.StaffIds.Distinct().Count())
                {
                    return BadRequest("One or more staff IDs not found");
                }

                guest.Staffs = staff.ToList();
            }

            if (dto.Room != null)
            {
                if (guest.Room == null)
                {
                    guest.Room = new Room();
                }

                guest.Room.RoomNumber = dto.Room.RoomNumber;
                guest.Room.Type = dto.Room.Type;
            }

            guestRepo.Update(guest);
            await guestRepo.Save();

            return Ok("guest's data updated successfully");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var guest = await guestRepo.GetById(id);

            if (guest == null)
            {
                return NotFound("Guest not found");
            }

            guestRepo.Delete(guest);
            await guestRepo.Save();

            return Ok("Guest deleted successfully");
        }
    }
}
