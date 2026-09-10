using AssignmentPortal.API.Data;
using AssignmentPortal.API.Interfaces;
using AssignmentPortal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AssignmentPortal.API.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly ApplicationDbContext _context;

        public AssignmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Assignment>> GetAllAsync()
        {
            return await _context.Assignments
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<List<Assignment>> GetByTeacherAsync(long teacherId)
        {
            return await _context.Assignments
                .Where(x => x.TeacherId == teacherId && x.IsActive)
                .OrderByDescending(x => x.CreatedDate)
                .ToListAsync();
        }

        public async Task<Assignment?> GetByIdAsync(long id)
        {
            return await _context.Assignments
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);
        }

        public async Task<Assignment> CreateAsync(Assignment assignment)
        {
            assignment.IsActive = true;
            assignment.CreatedDate = DateTime.Now;

            _context.Assignments.Add(assignment);

            await _context.SaveChangesAsync();

            return assignment;
        }

        public async Task<bool> UpdateAsync(
            long id,
            Assignment assignment)
        {
            var existingAssignment = await _context.Assignments
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

            if (existingAssignment == null)
                return false;

            existingAssignment.Title = assignment.Title;
            existingAssignment.Description = assignment.Description;
            existingAssignment.DueDate = assignment.DueDate;
            existingAssignment.TotalMarks = assignment.TotalMarks;

            existingAssignment.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var assignment = await _context.Assignments
                .FirstOrDefaultAsync(x => x.Id == id && x.IsActive);

            if (assignment == null)
                return false;

            assignment.IsActive = false;
            assignment.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}