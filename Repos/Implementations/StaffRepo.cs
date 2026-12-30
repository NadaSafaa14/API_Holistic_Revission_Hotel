using ApiExam8.Models;
using ApiExam8.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiExam8.Repos.Implementations
{
    public class StaffRepo : GenericRepo<Staff> , IStaffRepo
    {
        protected readonly AppDbContext _context;

        public StaffRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ICollection<Staff?>> GetStaffByIds(ICollection<int> IDs)
        {
            return await _context.Staffs
                .Where(s => IDs.Contains(s.Id))
                .ToListAsync();
        }

        public async Task<Staff?> GetStaffByIdWithDept(int id)
        {
            return await _context.Staffs.Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}