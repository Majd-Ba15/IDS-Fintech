using fintech.Models;
using fintech.Repositories;

namespace fintech.Services
{
    public class StudentService
    {
        private readonly StudentRepository _repo;

        public StudentService(StudentRepository repo)
        {
            _repo = repo;
        }

        public List<Student> GetAllStudents()
        {
            return _repo.GetAll();
        }

        public Student? GetStudent(int id)
        {
            return _repo.GetById(id);
        }

        public Student CreateStudent(Student student)
        {
            return _repo.Add(student);
        }

        public Student? UpdateStudent(int id, Student student)
        {
            return _repo.Update(id, student);
        }

        public bool DeleteStudent(int id)
        {
            return _repo.Delete(id);
        }
    }
}