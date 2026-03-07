using fintech.Models;
using fintech.Services;
using Microsoft.AspNetCore.Mvc;

namespace fintech.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentsController(StudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _service.GetAllStudentsAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetStudentAsync(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            var result = await _service.CreateStudentAsync(student);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student student)
        {
            var s = await _service.UpdateStudentAsync(id, student);

            if (s == null)
                return NotFound();

            return Ok(s);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteStudentAsync(id);

            if (!result)
                return NotFound();

            return Ok("Deleted Successfully");
        }

        
        [HttpGet("calculate")]
        public async Task<IActionResult> Calculate()
        {
            var result = await _service.RandomCalculationAsync();
            return Ok(result);
        }

        
        [HttpGet("parallel")]
        public async Task<IActionResult> Parallel()
        {
            var result = await _service.ParallelCalculationAsync();
            return Ok(result);
        }
    }
}