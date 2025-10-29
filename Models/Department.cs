namespace SIMS.Models
{
    /// <summary>
    /// Represents an academic department in the university
    /// Demonstrates encapsulation with private fields and public properties
    /// </summary>
    public class Department
    {
        // Private fields (encapsulation)
        private string departmentId;
        private string departmentName;
        private string headOfDepartment;
        private List<Course> courses;
        private List<Lecturer> lecturers;

        /// <summary>
        /// Unique identifier for the department
        /// </summary>
        public string DepartmentId
        {
            get { return departmentId; }
            set { departmentId = value; }
        }

        /// <summary>
        /// Name of the department
        /// </summary>
        public string DepartmentName
        {
            get { return departmentName; }
            set { departmentName = value; }
        }

        /// <summary>
        /// Name of the head of department
        /// </summary>
        public string HeadOfDepartment
        {
            get { return headOfDepartment; }
            set { headOfDepartment = value; }
        }

        /// <summary>
        /// List of courses offered by the department (composition)
        /// </summary>
        public List<Course> Courses
        {
            get { return courses; }
            set { courses = value; }
        }

        /// <summary>
        /// List of lecturers in the department (aggregation)
        /// </summary>
        public List<Lecturer> Lecturers
        {
            get { return lecturers; }
            set { lecturers = value; }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Department()
        {
            departmentId = string.Empty;
            departmentName = string.Empty;
            headOfDepartment = string.Empty;
            courses = new List<Course>();
            lecturers = new List<Lecturer>();
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="departmentId">Department ID</param>
        /// <param name="departmentName">Department name</param>
        /// <param name="headOfDepartment">Head of department</param>
        public Department(string departmentId, string departmentName, string headOfDepartment)
        {
            this.departmentId = departmentId;
            this.departmentName = departmentName;
            this.headOfDepartment = headOfDepartment;
            this.courses = new List<Course>();
            this.lecturers = new List<Lecturer>();
        }

        /// <summary>
        /// Adds a course to the department
        /// </summary>
        /// <param name="course">Course to add</param>
        public void AddCourse(Course course)
        {
            if (course != null && !courses.Contains(course))
            {
                courses.Add(course);
            }
        }

        /// <summary>
        /// Adds a lecturer to the department
        /// </summary>
        /// <param name="lecturer">Lecturer to add</param>
        public void AddLecturer(Lecturer lecturer)
        {
            if (lecturer != null && !lecturers.Contains(lecturer))
            {
                lecturers.Add(lecturer);
            }
        }

        /// <summary>
        /// Gets the number of courses in the department
        /// </summary>
        /// <returns>Course count</returns>
        public int GetCourseCount()
        {
            return courses.Count;
        }

        /// <summary>
        /// Gets the number of lecturers in the department
        /// </summary>
        /// <returns>Lecturer count</returns>
        public int GetLecturerCount()
        {
            return lecturers.Count;
        }
    }
}
