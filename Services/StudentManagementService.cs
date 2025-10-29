using SIMS.Models;

namespace SIMS.Services
{
    /// <summary>
    /// Service class to manage all entities in the system
    /// Provides in-memory data storage and business logic
    /// </summary>
    public class StudentManagementService
    {
        // In-memory data storage
        private List<Student> students;
        private List<Lecturer> lecturers;
        private List<Course> courses;
        private List<Department> departments;
        private List<Enrollment> enrollments;

        /// <summary>
        /// Constructor initializes all data collections
        /// </summary>
        public StudentManagementService()
        {
            students = new List<Student>();
            lecturers = new List<Lecturer>();
            courses = new List<Course>();
            departments = new List<Department>();
            enrollments = new List<Enrollment>();
        }

        // Student operations
        public void AddStudent(Student student)
        {
            if (student != null && !students.Any(s => s.Id == student.Id))
            {
                students.Add(student);
            }
        }

        public List<Student> GetAllStudents() => students;

        public Student? GetStudentById(string id) => students.FirstOrDefault(s => s.Id == id);

        public Student? GetStudentByStudentNumber(string studentNumber) 
            => students.FirstOrDefault(s => s.StudentNumber == studentNumber);

        // Lecturer operations
        public void AddLecturer(Lecturer lecturer)
        {
            if (lecturer != null && !lecturers.Any(l => l.Id == lecturer.Id))
            {
                lecturers.Add(lecturer);
            }
        }

        public List<Lecturer> GetAllLecturers() => lecturers;

        public Lecturer? GetLecturerById(string id) => lecturers.FirstOrDefault(l => l.Id == id);

        // Course operations
        public void AddCourse(Course course)
        {
            if (course != null && !courses.Any(c => c.CourseId == course.CourseId))
            {
                courses.Add(course);
            }
        }

        public List<Course> GetAllCourses() => courses;

        public Course? GetCourseById(string id) => courses.FirstOrDefault(c => c.CourseId == id);

        public Course? GetCourseByCourseCode(string courseCode) 
            => courses.FirstOrDefault(c => c.CourseCode == courseCode);

        // Department operations
        public void AddDepartment(Department department)
        {
            if (department != null && !departments.Any(d => d.DepartmentId == department.DepartmentId))
            {
                departments.Add(department);
            }
        }

        public List<Department> GetAllDepartments() => departments;

        // Enrollment operations
        public void AddEnrollment(Enrollment enrollment)
        {
            if (enrollment != null)
            {
                enrollments.Add(enrollment);
                enrollment.Student.EnrollInCourse(enrollment);
                enrollment.Course.AddEnrollment(enrollment);
            }
        }

        public List<Enrollment> GetAllEnrollments() => enrollments;

        public Enrollment? GetEnrollmentById(string id) 
            => enrollments.FirstOrDefault(e => e.EnrollmentId == id);

        public List<Enrollment> GetEnrollmentsByStudent(string studentId)
            => enrollments.Where(e => e.Student.Id == studentId).ToList();

        public List<Enrollment> GetEnrollmentsByCourse(string courseId)
            => enrollments.Where(e => e.Course.CourseId == courseId).ToList();

        /// <summary>
        /// Generates next available ID for entities
        /// </summary>
        public string GenerateId(string prefix)
        {
            return $"{prefix}{Guid.NewGuid().ToString().Substring(0, 8)}";
        }
    }
}
