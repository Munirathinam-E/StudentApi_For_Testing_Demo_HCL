using StudentApi.Models;

namespace StudentApi.Services
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();

        public List<Student> GetAll()
        {
            return students;
        }

        public Student Add(Student student)
        {
            students.Add(student);
            return student;
        }
    }
}
