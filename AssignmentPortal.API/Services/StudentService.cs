using AssignmentPortal.API.Data;
using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentPortal.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(long id)
        {
            return await _context.Students
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Student> CreateAsync(Student student)
        {
            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            return student;
        }

        public async Task<bool> UpdateAsync(
            long id,
            Student student)
        {
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(x => x.Id == id);

            if (existingStudent == null)
                return false;

            existingStudent.Name = student.Name;
            existingStudent.IsActive = student.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(x => x.Id == id);

            if (student == null)
                return false;

            student.IsActive = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}