using fintech.Models;

namespace fintech.Repositories
{
    public class StudentRepository
    {
        private readonly FintechContext _context;

        public StudentRepository(FintechContext context)
        {
            _context = context;
        }

        // GET ALL
        public List<Student> GetAll()
        {
            return _context.Students.ToList();
        }

        // GET BY ID
        public Student? GetById(int id)
        {
            return _context.Students.Find(id);
        }

        // CREATE
        public Student Add(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();

            return student;
        }

        // UPDATE
        public Student? Update(int id, Student student)
        {
            var s = _context.Students.Find(id);

            if (s == null)
                return null;

            s.StudentName = student.StudentName;
            s.MajorId = student.MajorId;
            s.AverageGrade = student.AverageGrade;

            _context.SaveChanges();

            return s;
        }

        // DELETE
        public bool Delete(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return false;

            _context.Students.Remove(student);
            _context.SaveChanges();

            return true;
        }
    }
}