using fintech.Models;
using fintech.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace fintech.Services
{
    public class StudentService
    {
        private readonly StudentRepository _repo;
        private readonly IMemoryCache _cache;

        public StudentService(StudentRepository repo, IMemoryCache cache)
        {
            _repo = repo;
            _cache = cache;
        }

       
        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            if (!_cache.TryGetValue("students", out IEnumerable<Student> students))
            {
                students = await _repo.GetAllAsync();

                var options = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromMinutes(5));

                _cache.Set("students", students, options);
            }

            return students;
        }

        public async Task<Student?> GetStudentAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<Student> CreateStudentAsync(Student student)
        {
            return await _repo.CreateAsync(student);
        }

        public async Task<Student?> UpdateStudentAsync(int id, Student student)
        {
            return await _repo.UpdateAsync(id, student);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }

       
        public async Task<int> RandomCalculationAsync()
        {
            var task = Task.Run(() =>
            {
                Random r = new Random();
                return r.Next(1, 100) + r.Next(1, 100);
            });

            return await task;
        }

        
        public async Task<object> ParallelCalculationAsync()
        {
            var task1 = Task.Run(() => new Random().Next(1, 100));
            var task2 = Task.Run(() => new Random().Next(100, 200));
            var task3 = Task.Run(() => new Random().Next(200, 300));

            await Task.WhenAll(task1, task2, task3);

            return new
            {
                Result1 = task1.Result,
                Result2 = task2.Result,
                Result3 = task3.Result,
                Total = task1.Result + task2.Result + task3.Result
            };
        }
    }
}