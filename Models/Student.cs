using SIMS.Interfaces;

namespace SIMS.Models
{
    /// <summary>
    /// Represents a student in the university system
    /// Inherits from Person and implements IReportable interface
    /// Demonstrates inheritance, polymorphism, and interface implementation
    /// </summary>
    public class Student : Person, IReportable
    {
        // Private fields (encapsulation)
        private string studentNumber;
        private string program;
        private DateTime enrollmentDate;
        private List<Enrollment> enrollments;

        /// <summary>
        /// Unique student registration number
        /// </summary>
        public string StudentNumber
        {
            get { return studentNumber; }
            set { studentNumber = value; }
        }

        /// <summary>
        /// Academic program/course of study
        /// </summary>
        public string Program
        {
            get { return program; }
            set { program = value; }
        }

        /// <summary>
        /// Date when student enrolled at the university
        /// </summary>
        public DateTime EnrollmentDate
        {
            get { return enrollmentDate; }
            set { enrollmentDate = value; }
        }

        /// <summary>
        /// List of course enrollments (composition)
        /// </summary>
        public List<Enrollment> Enrollments
        {
            get { return enrollments; }
            set { enrollments = value; }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Student() : base()
        {
            studentNumber = string.Empty;
            program = string.Empty;
            enrollmentDate = DateTime.Now;
            enrollments = new List<Enrollment>();
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="id">Student ID</param>
        /// <param name="name">Student name</param>
        /// <param name="email">Student email</param>
        /// <param name="studentNumber">Student registration number</param>
        /// <param name="program">Academic program</param>
        public Student(string id, string name, string email, string studentNumber, string program)
            : base(id, name, email)
        {
            this.studentNumber = studentNumber;
            this.program = program;
            this.enrollmentDate = DateTime.Now;
            this.enrollments = new List<Enrollment>();
        }

        /// <summary>
        /// Overrides GetDetails method to provide student-specific information
        /// Demonstrates polymorphism
        /// </summary>
        /// <returns>Detailed student information</returns>
        public override string GetDetails()
        {
            return $"Student ID: {Id}, Name: {Name}, Email: {Email}, " +
                   $"Student #: {StudentNumber}, Program: {Program}, " +
                   $"Enrolled: {EnrollmentDate.ToShortDateString()}";
        }

        /// <summary>
        /// Overrides GetRole method
        /// Demonstrates polymorphism
        /// </summary>
        /// <returns>Role as "Student"</returns>
        public override string GetRole()
        {
            return "Student";
        }

        /// <summary>
        /// Enrolls the student in a course
        /// </summary>
        /// <param name="enrollment">Enrollment object</param>
        public void EnrollInCourse(Enrollment enrollment)
        {
            if (enrollment != null)
            {
                enrollments.Add(enrollment);
            }
        }

        /// <summary>
        /// Calculates the student's GPA based on all enrollments
        /// </summary>
        /// <returns>GPA value (0.0 - 4.0)</returns>
        public double CalculateGPA()
        {
            if (enrollments.Count == 0)
                return 0.0;

            double totalPoints = 0;
            int gradedCourses = 0;

            foreach (var enrollment in enrollments)
            {
                if (enrollment.CourseGrade.HasValue)
                {
                    totalPoints += GetGradePoint(enrollment.CourseGrade.Value);
                    gradedCourses++;
                }
            }

            return gradedCourses > 0 ? totalPoints / gradedCourses : 0.0;
        }

        /// <summary>
        /// Converts letter grade to grade point
        /// </summary>
        /// <param name="grade">Letter grade</param>
        /// <returns>Grade point value</returns>
        private double GetGradePoint(Grade grade)
        {
            return grade switch
            {
                Grade.A => 4.0,
                Grade.B => 3.0,
                Grade.C => 2.0,
                Grade.D => 1.0,
                Grade.F => 0.0,
                _ => 0.0
            };
        }

        /// <summary>
        /// Implementation of IReportable interface
        /// Generates a comprehensive student report
        /// </summary>
        /// <returns>Formatted student report</returns>
        public string GenerateReport()
        {
            var report = new System.Text.StringBuilder();
            report.AppendLine("========================================");
            report.AppendLine("         STUDENT REPORT");
            report.AppendLine("========================================");
            report.AppendLine(GetDetails());
            report.AppendLine($"Current GPA: {CalculateGPA():F2}");
            report.AppendLine("\nEnrolled Courses:");
            
            if (enrollments.Count == 0)
            {
                report.AppendLine("  No course enrollments yet.");
            }
            else
            {
                foreach (var enrollment in enrollments)
                {
                    string gradeStr = enrollment.CourseGrade.HasValue 
                        ? enrollment.CourseGrade.Value.ToString() 
                        : "Not Graded";
                    report.AppendLine($"  - {enrollment.Course.CourseName} ({enrollment.Course.CourseCode}): {gradeStr}");
                }
            }
            
            report.AppendLine("========================================");
            return report.ToString();
        }
    }
}
