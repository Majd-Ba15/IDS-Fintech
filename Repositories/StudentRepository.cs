using fintech.Models;
using Microsoft.EntityFrameworkCore;

namespace fintech.Repositories
{
    public class StudentRepository
    {
        private readonly FintechContext _context;

        public StudentRepository(FintechContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> CreateAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> UpdateAsync(int id, Student student)
        {
            var s = await _context.Students.FindAsync(id);

            if (s == null)
                return null;

            s.StudentName = student.StudentName;
            s.MajorId = student.MajorId;
            s.AverageGrade = student.AverageGrade;

            await _context.SaveChangesAsync();

            return s;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var s = await _context.Students.FindAsync(id);

            if (s == null)
                return false;

            _context.Students.Remove(s);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}