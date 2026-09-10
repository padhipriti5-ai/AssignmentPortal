using AssignmentPortal.API.Models;

namespace AssignmentPortal.API.Interfaces
{
    public interface IAssignmentService
    {
        Task<List<Assignment>> GetAllAsync();

        Task<List<Assignment>> GetByTeacherAsync(long teacherId);

        Task<Assignment?> GetByIdAsync(long id);

        Task<Assignment> CreateAsync(Assignment assignment);

        Task<bool> UpdateAsync(long id, Assignment assignment);

        Task<bool> DeleteAsync(long id);
    }
}