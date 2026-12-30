using ApiExam8.Models;

namespace ApiExam8.Repos.Interfaces
{
    public interface IStaffRepo : IGenericRepo<Staff>
    {
        Task<Staff?> GetStaffByIdWithDept(int id);
        Task<ICollection<Staff?>> GetStaffByIds(ICollection<int> IDs);
    }
}