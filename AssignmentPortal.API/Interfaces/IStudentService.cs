using AssignmentPortal.API.Models;

namespace AssignmentPortal.API.Interfaces
{
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();

        Task<Student?> GetByIdAsync(long id);

        Task<Student> CreateAsync(Student student);

        Task<bool> UpdateAsync(long id, Student student);

        Task<bool> DeleteAsync(long id);
    }
}