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

        // GET ALL
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllStudents());
        }

        // GET BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetStudent(id);

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST
        [HttpPost]
        public IActionResult Create(Student student)
        {
            return Ok(_service.CreateStudent(student));
        }

        // PUT
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student student)
        {
            var s = _service.UpdateStudent(id, student);

            if (s == null)
                return NotFound();

            return Ok(s);
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var result = _service.DeleteStudent(id);

            if (!result)
                return NotFound();

            return Ok("Deleted Successfully");
        }
    }
}