namespace SIMS.Models
{
    /// <summary>
    /// Represents a student's enrollment in a course
    /// Demonstrates composition and use of enum and struct types
    /// </summary>
    public class Enrollment
    {
        // Private fields (encapsulation)
        private string enrollmentId;
        private Student student;
        private Course course;
        private Term academicTerm;
        private Grade? courseGrade;
        private DateTime enrollmentDate;

        /// <summary>
        /// Unique enrollment identifier
        /// </summary>
        public string EnrollmentId
        {
            get { return enrollmentId; }
            set { enrollmentId = value; }
        }

        /// <summary>
        /// Student enrolled in the course (association)
        /// </summary>
        public Student Student
        {
            get { return student; }
            set { student = value; }
        }

        /// <summary>
        /// Course in which student is enrolled (association)
        /// </summary>
        public Course Course
        {
            get { return course; }
            set { course = value; }
        }

        /// <summary>
        /// Academic term for this enrollment (struct integration)
        /// Demonstrates use of Term struct
        /// </summary>
        public Term AcademicTerm
        {
            get { return academicTerm; }
            set { academicTerm = value; }
        }

        /// <summary>
        /// Grade received in the course (enum integration)
        /// Demonstrates use of Grade enum
        /// Nullable to represent ungraded enrollments
        /// </summary>
        public Grade? CourseGrade
        {
            get { return courseGrade; }
            set { courseGrade = value; }
        }

        /// <summary>
        /// Date of enrollment
        /// </summary>
        public DateTime EnrollmentDate
        {
            get { return enrollmentDate; }
            set { enrollmentDate = value; }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Enrollment()
        {
            enrollmentId = string.Empty;
            student = new Student();
            course = new Course();
            academicTerm = new Term(DateTime.Now.Year, 1);
            courseGrade = null;
            enrollmentDate = DateTime.Now;
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="enrollmentId">Enrollment ID</param>
        /// <param name="student">Student object</param>
        /// <param name="course">Course object</param>
        /// <param name="academicTerm">Academic term (struct)</param>
        public Enrollment(string enrollmentId, Student student, Course course, Term academicTerm)
        {
            this.enrollmentId = enrollmentId;
            this.student = student;
            this.course = course;
            this.academicTerm = academicTerm;
            this.courseGrade = null;
            this.enrollmentDate = DateTime.Now;
        }

        /// <summary>
        /// Assigns a grade to the enrollment
        /// Demonstrates use of Grade enum
        /// </summary>
        /// <param name="grade">Grade to assign</param>
        public void AssignGrade(Grade grade)
        {
            this.courseGrade = grade;
        }

        /// <summary>
        /// Gets enrollment details
        /// </summary>
        /// <returns>Formatted string with enrollment information</returns>
        public string GetEnrollmentDetails()
        {
            string gradeStr = courseGrade.HasValue ? courseGrade.Value.ToString() : "Not Graded";
            return $"Enrollment ID: {EnrollmentId}, Student: {Student.Name}, " +
                   $"Course: {Course.CourseName} ({Course.CourseCode}), " +
                   $"Term: {AcademicTerm}, Grade: {gradeStr}";
        }
    }
}
