using SIMS.Interfaces;

namespace SIMS.Models
{
    /// <summary>
    /// Represents a course in the university system
    /// Implements IReportable interface
    /// Demonstrates encapsulation and interface implementation
    /// </summary>
    public class Course : IReportable
    {
        // Private fields (encapsulation)
        private string courseId;
        private string courseCode;
        private string courseName;
        private int creditHours;
        private string description;
        private Lecturer? instructor;
        private List<Enrollment> enrollments;

        /// <summary>
        /// Unique identifier for the course
        /// </summary>
        public string CourseId
        {
            get { return courseId; }
            set { courseId = value; }
        }

        /// <summary>
        /// Course code (e.g., CS101)
        /// </summary>
        public string CourseCode
        {
            get { return courseCode; }
            set { courseCode = value; }
        }

        /// <summary>
        /// Full name of the course
        /// </summary>
        public string CourseName
        {
            get { return courseName; }
            set { courseName = value; }
        }

        /// <summary>
        /// Number of credit hours
        /// </summary>
        public int CreditHours
        {
            get { return creditHours; }
            set { creditHours = value; }
        }

        /// <summary>
        /// Course description
        /// </summary>
        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        /// <summary>
        /// Lecturer teaching the course (association)
        /// </summary>
        public Lecturer? Instructor
        {
            get { return instructor; }
            set { instructor = value; }
        }

        /// <summary>
        /// List of student enrollments (composition)
        /// </summary>
        public List<Enrollment> Enrollments
        {
            get { return enrollments; }
            set { enrollments = value; }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Course()
        {
            courseId = string.Empty;
            courseCode = string.Empty;
            courseName = string.Empty;
            creditHours = 0;
            description = string.Empty;
            instructor = null;
            enrollments = new List<Enrollment>();
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="courseId">Course ID</param>
        /// <param name="courseCode">Course code</param>
        /// <param name="courseName">Course name</param>
        /// <param name="creditHours">Credit hours</param>
        /// <param name="description">Course description</param>
        public Course(string courseId, string courseCode, string courseName, 
                     int creditHours, string description)
        {
            this.courseId = courseId;
            this.courseCode = courseCode;
            this.courseName = courseName;
            this.creditHours = creditHours;
            this.description = description;
            this.instructor = null;
            this.enrollments = new List<Enrollment>();
        }

        /// <summary>
        /// Assigns an instructor to the course
        /// </summary>
        /// <param name="lecturer">Lecturer to assign</param>
        public void AssignInstructor(Lecturer lecturer)
        {
            this.instructor = lecturer;
            if (lecturer != null)
            {
                lecturer.AssignCourse(this);
            }
        }

        /// <summary>
        /// Adds a student enrollment to the course
        /// </summary>
        /// <param name="enrollment">Enrollment to add</param>
        public void AddEnrollment(Enrollment enrollment)
        {
            if (enrollment != null && !enrollments.Contains(enrollment))
            {
                enrollments.Add(enrollment);
            }
        }

        /// <summary>
        /// Gets the number of students enrolled in the course
        /// </summary>
        /// <returns>Enrollment count</returns>
        public int GetEnrollmentCount()
        {
            return enrollments.Count;
        }

        /// <summary>
        /// Gets a list of all enrolled students
        /// </summary>
        /// <returns>List of students</returns>
        public List<Student> GetEnrolledStudents()
        {
            var students = new List<Student>();
            foreach (var enrollment in enrollments)
            {
                students.Add(enrollment.Student);
            }
            return students;
        }

        /// <summary>
        /// Implementation of IReportable interface
        /// Generates a comprehensive course report
        /// </summary>
        /// <returns>Formatted course report</returns>
        public string GenerateReport()
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine("========================================");
            report.AppendLine("         COURSE REPORT");
            report.AppendLine("========================================");
            report.AppendLine($"Course Code: {CourseCode}");
            report.AppendLine($"Course Name: {CourseName}");
            report.AppendLine($"Credit Hours: {CreditHours}");
            report.AppendLine($"Description: {Description}");
            report.AppendLine($"Instructor: {(Instructor != null ? Instructor.Name : "Not Assigned")}");
            report.AppendLine($"Total Enrollments: {enrollments.Count}");
            
            if (enrollments.Count > 0)
            {
                report.AppendLine("\nEnrolled Students:");
                foreach (var enrollment in enrollments)
                {
                    string gradeStr = enrollment.CourseGrade.HasValue 
                        ? enrollment.CourseGrade.Value.ToString() 
                        : "Not Graded";
                    report.AppendLine($"  - {enrollment.Student.Name} ({enrollment.Student.StudentNumber}): {gradeStr}");
                }
            }
            else
            {
                report.AppendLine("\nNo students enrolled yet.");
            }
            
            report.AppendLine("========================================");
            return report.ToString();
        }
    }
}
