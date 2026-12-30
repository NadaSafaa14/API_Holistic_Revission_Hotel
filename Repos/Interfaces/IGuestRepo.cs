using ApiExam8.Models;

namespace ApiExam8.Repos.Interfaces
{
    public interface IGuestRepo : IGenericRepo<Guest>
    {
        Task<IEnumerable<Guest?>> GetGuestsWithStaff();
        Task<Guest?> GetGuestWithStaffAndRoom(int id); 
    }
} 