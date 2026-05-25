using StudentApi.Data;
using StudentApi.DTOs;
using StudentApi.Models;

namespace StudentApi.Services
{
    public class StudentService
    {

        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Student> GetAllStudents()
        {
            return _context.Students.ToList();
        }

        public Student GetStudentById(int id)
        {
            return _context.Students.Find(id);

        }

        public Student AddStudent(StudentDTO studentDTO) { 
          Student student = new Student()
          {
              Id = studentDTO.Id,
              Name = studentDTO.Name,
              Age = studentDTO.Age,
              Course = studentDTO.Course,
              Fess = studentDTO.Fess,
          };

            _context.Students.Add(student);
            _context.SaveChanges();
            return student;

        }

        public Student UpdateStudent(StudentDTO studentDTO, int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
            {
                return null;
            }

            student.Name = studentDTO.Name;
            student.Age = studentDTO.Age;
            student.Course = studentDTO.Course;
            student.Fess = studentDTO.Fess;

            _context.SaveChanges();

            return student;
        }

        public bool DeleteStudent(int id)
        {
            var student= _context.Students.Find(id);
            if(student == null)
            {
                return false;
            }

            _context.Students.Remove(student);
            _context.SaveChanges();
            return true;
        }

        public List<Student> FilterStudent()
        {
            return _context.Students
                .Where(x => x.Age > 20)
                .ToList();
        }

        public List<Student> SortStudent()
        {
            return _context.Students
                .OrderBy(x => x.Fess)
                .ToList();
        }

    }
}
