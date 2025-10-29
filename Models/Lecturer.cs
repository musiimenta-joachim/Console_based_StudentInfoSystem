namespace SIMS.Models
{
    /// <summary>
    /// Represents a lecturer in the university system
    /// Inherits from Person abstract class
    /// Demonstrates inheritance and polymorphism
    /// </summary>
    public class Lecturer : Person
    {
        // Private fields (encapsulation)
        private string employeeId;
        private string specialization;
        private string officeLocation;
        private List<Course> coursesTaught;

        /// <summary>
        /// Unique employee identifier
        /// </summary>
        public string EmployeeId
        {
            get { return employeeId; }
            set { employeeId = value; }
        }

        /// <summary>
        /// Area of specialization/expertise
        /// </summary>
        public string Specialization
        {
            get { return specialization; }
            set { specialization = value; }
        }

        /// <summary>
        /// Office room/location
        /// </summary>
        public string OfficeLocation
        {
            get { return officeLocation; }
            set { officeLocation = value; }
        }

        /// <summary>
        /// List of courses taught by the lecturer (aggregation)
        /// </summary>
        public List<Course> CoursesTaught
        {
            get { return coursesTaught; }
            set { coursesTaught = value; }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Lecturer() : base()
        {
            employeeId = string.Empty;
            specialization = string.Empty;
            officeLocation = string.Empty;
            coursesTaught = new List<Course>();
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="id">Lecturer ID</param>
        /// <param name="name">Lecturer name</param>
        /// <param name="email">Lecturer email</param>
        /// <param name="employeeId">Employee ID</param>
        /// <param name="specialization">Area of specialization</param>
        /// <param name="officeLocation">Office location</param>
        public Lecturer(string id, string name, string email, string employeeId, 
                       string specialization, string officeLocation)
            : base(id, name, email)
        {
            this.employeeId = employeeId;
            this.specialization = specialization;
            this.officeLocation = officeLocation;
            this.coursesTaught = new List<Course>();
        }

        /// <summary>
        /// Overrides GetDetails method to provide lecturer-specific information
        /// Demonstrates polymorphism
        /// </summary>
        /// <returns>Detailed lecturer information</returns>
        public override string GetDetails()
        {
            return $"Lecturer ID: {Id}, Name: {Name}, Email: {Email}, " +
                   $"Employee ID: {EmployeeId}, Specialization: {Specialization}, " +
                   $"Office: {OfficeLocation}";
        }

        /// <summary>
        /// Overrides GetRole method
        /// Demonstrates polymorphism
        /// </summary>
        /// <returns>Role as "Lecturer"</returns>
        public override string GetRole()
        {
            return "Lecturer";
        }

        /// <summary>
        /// Assigns a course to the lecturer
        /// </summary>
        /// <param name="course">Course to teach</param>
        public void AssignCourse(Course course)
        {
            if (course != null && !coursesTaught.Contains(course))
            {
                coursesTaught.Add(course);
            }
        }

        /// <summary>
        /// Gets the number of courses taught by the lecturer
        /// </summary>
        /// <returns>Course count</returns>
        public int GetCourseLoad()
        {
            return coursesTaught.Count;
        }
    }
}
