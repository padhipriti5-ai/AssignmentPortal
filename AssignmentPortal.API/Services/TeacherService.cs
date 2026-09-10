using AssignmentPortal.API.Data;
using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentPortal.API.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly ApplicationDbContext _context;

        public TeacherService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Teacher>> GetAllAsync()
        {
            return await _context.Teachers
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<Teacher?> GetByIdAsync(long id)
        {
            return await _context.Teachers
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Teacher> CreateAsync(Teacher teacher)
        {
            _context.Teachers.Add(teacher);

            await _context.SaveChangesAsync();

            return teacher;
        }

        public async Task<bool> UpdateAsync(
            long id,
            Teacher teacher)
        {
            var existingTeacher = await _context.Teachers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (existingTeacher == null)
                return false;

            existingTeacher.Name = teacher.Name;
            existingTeacher.IsActive = teacher.IsActive;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var teacher = await _context.Teachers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (teacher == null)
                return false;

            teacher.IsActive = false;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}