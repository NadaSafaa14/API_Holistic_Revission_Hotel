using ApiExam8.Models;
using ApiExam8.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiExam8.Repos.Implementations
{
    public class GuestRepo : GenericRepo<Guest>, IGuestRepo
    {
        protected readonly AppDbContext _context;

        public GuestRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Guest?>> GetGuestsWithStaff()
        {
            return await _context.Guests
                .Include(g => g.Staffs)
                .Include(g => g.Room)
                .ToListAsync();
        }

        public async Task<Guest?> GetGuestWithStaffAndRoom(int id)
        {
            return await _context.Guests
                .Include(g => g.Staffs)
                .Include(g => g.Room)
                .FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}