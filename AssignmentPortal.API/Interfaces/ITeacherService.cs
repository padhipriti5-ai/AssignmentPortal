using AssignmentPortal.API.Models;

namespace AssignmentPortal.API.Interfaces
{
    public interface ITeacherService
    {
        Task<List<Teacher>> GetAllAsync();

        Task<Teacher?> GetByIdAsync(long id);

        Task<Teacher> CreateAsync(Teacher teacher);

        Task<bool> UpdateAsync(long id, Teacher teacher);

        Task<bool> DeleteAsync(long id);
    }
}