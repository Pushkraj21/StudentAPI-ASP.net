
using Microsoft.AspNetCore.Mvc;
using StudentApi.DTOs;
using StudentApi.Services;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentService _studentService;

        public StudentsController(StudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult GetStudent()
        {
            var student = _studentService.GetAllStudents();
            return Ok(student);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {

            var student = _studentService.GetStudentById(id);

            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok(student);
        }

        [HttpPost]
        public IActionResult AddStudent(StudentDTO studentDTO)
        {

            return Ok(_studentService.AddStudent(studentDTO));
        }

        [HttpPut]
        public IActionResult UpdateStudent(int id, StudentDTO studentDTO)
        {
            var student = _studentService.UpdateStudent(studentDTO, id);
            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok(student);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _studentService.DeleteStudent(id);
            if (student == null)
            {
                return NotFound("student not found");
            }
            return Ok("student deleted");
        }

        [HttpGet("filter")]
        public IActionResult FilterStudents()
        {
            var students = _studentService.FilterStudent();

            return Ok(students);
        }

        // SORT
        [HttpGet("sort")]
        public IActionResult SortStudents()
        {
            var students = _studentService.SortStudent();

            return Ok(students);
        }
    

}
}
