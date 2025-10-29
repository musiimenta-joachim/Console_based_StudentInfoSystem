using SIMS.Models;
using SIMS.Services;
using SIMS.Interfaces;

namespace SIMS
{
    /// <summary>
    /// Main program class for the Student Information Management System
    /// Implements menu-driven console interface with input validation
    /// </summary>
    class Program
    {
        private static StudentManagementService service = new StudentManagementService();

        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("  STUDENT INFORMATION MANAGEMENT SYSTEM");
            Console.WriteLine("  University of Saint Joseph Mbarara");
            Console.WriteLine("========================================\n");

            // Seed some initial data for demonstration
            SeedInitialData();

            bool running = true;
            while (running)
            {
                DisplayMainMenu();
                string choice = GetValidInput("Enter your choice: ");

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddStudent();
                            break;
                        case "2":
                            ListStudents();
                            break;
                        case "3":
                            AddLecturer();
                            break;
                        case "4":
                            ListLecturers();
                            break;
                        case "5":
                            AddCourse();
                            break;
                        case "6":
                            ListCourses();
                            break;
                        case "7":
                            EnrollStudentInCourse();
                            break;
                        case "8":
                            AssignGrade();
                            break;
                        case "9":
                            GenerateStudentReport();
                            break;
                        case "10":
                            GenerateCourseReport();
                            break;
                        case "11":
                            DemonstratePolymorphism();
                            break;
                        case "12":
                            DemonstrateConstructors();
                            break;
                        case "0":
                            running = false;
                            Console.WriteLine("\nThank you for using SIMS. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("\nInvalid choice. Please try again.");
                            break;
                    }

                    if (running && choice != "0")
                    {
                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        /// <summary>
        /// Displays the main menu
        /// </summary>
        static void DisplayMainMenu()
        {
            Console.Clear();
            Console.WriteLine("\n========== MAIN MENU ==========");
            Console.WriteLine("1.  Add Student");
            Console.WriteLine("2.  List All Students");
            Console.WriteLine("3.  Add Lecturer");
            Console.WriteLine("4.  List All Lecturers");
            Console.WriteLine("5.  Add Course");
            Console.WriteLine("6.  List All Courses");
            Console.WriteLine("7.  Enroll Student in Course");
            Console.WriteLine("8.  Assign Grade to Student");
            Console.WriteLine("9.  Generate Student Report");
            Console.WriteLine("10. Generate Course Report");
            Console.WriteLine("11. Demonstrate Polymorphism");
            Console.WriteLine("12. Demonstrate Constructors");
            Console.WriteLine("0.  Exit");
            Console.WriteLine("===============================");
        }

        /// <summary>
        /// Gets validated input from user
        /// </summary>
        static string GetValidInput(string prompt)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            return input?.Trim() ?? string.Empty;
        }

        /// <summary>
        /// Gets validated integer input
        /// </summary>
        static int GetValidIntInput(string prompt)
        {
            while (true)
            {
                string input = GetValidInput(prompt);
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        }

        /// <summary>
        /// Adds a new student to the system
        /// </summary>
        static void AddStudent()
        {
            Console.WriteLine("\n========== ADD STUDENT ==========");
            
            string id = service.GenerateId("STU");
            string name = GetValidInput("Enter student name: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error: Name cannot be empty.");
                return;
            }

            string email = GetValidInput("Enter student email: ");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                Console.WriteLine("Error: Invalid email address.");
                return;
            }

            string studentNumber = GetValidInput("Enter student number: ");
            if (string.IsNullOrWhiteSpace(studentNumber))
            {
                Console.WriteLine("Error: Student number cannot be empty.");
                return;
            }

            string program = GetValidInput("Enter program of study: ");
            if (string.IsNullOrWhiteSpace(program))
            {
                Console.WriteLine("Error: Program cannot be empty.");
                return;
            }

            var student = new Student(id, name, email, studentNumber, program);
            service.AddStudent(student);
            
            Console.WriteLine($"\nStudent added successfully! ID: {id}");
        }

        /// <summary>
        /// Lists all students
        /// </summary>
        static void ListStudents()
        {
            Console.WriteLine("\n========== ALL STUDENTS ==========");
            var students = service.GetAllStudents();
            
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            foreach (var student in students)
            {
                Console.WriteLine($"\n{student.GetDetails()}");
                Console.WriteLine($"GPA: {student.CalculateGPA():F2}");
            }
        }

        /// <summary>
        /// Adds a new lecturer to the system
        /// </summary>
        static void AddLecturer()
        {
            Console.WriteLine("\n========== ADD LECTURER ==========");
            
            string id = service.GenerateId("LEC");
            string name = GetValidInput("Enter lecturer name: ");
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Error: Name cannot be empty.");
                return;
            }

            string email = GetValidInput("Enter lecturer email: ");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                Console.WriteLine("Error: Invalid email address.");
                return;
            }

            string employeeId = GetValidInput("Enter employee ID: ");
            string specialization = GetValidInput("Enter specialization: ");
            string office = GetValidInput("Enter office location: ");

            var lecturer = new Lecturer(id, name, email, employeeId, specialization, office);
            service.AddLecturer(lecturer);
            
            Console.WriteLine($"\nLecturer added successfully! ID: {id}");
        }

        /// <summary>
        /// Lists all lecturers
        /// </summary>
        static void ListLecturers()
        {
            Console.WriteLine("\n========== ALL LECTURERS ==========");
            var lecturers = service.GetAllLecturers();
            
            if (lecturers.Count == 0)
            {
                Console.WriteLine("No lecturers found.");
                return;
            }

            foreach (var lecturer in lecturers)
            {
                Console.WriteLine($"\n{lecturer.GetDetails()}");
                Console.WriteLine($"Course Load: {lecturer.GetCourseLoad()} courses");
            }
        }

        /// <summary>
        /// Adds a new course to the system
        /// </summary>
        static void AddCourse()
        {
            Console.WriteLine("\n========== ADD COURSE ==========");
            
            string id = service.GenerateId("CRS");
            string courseCode = GetValidInput("Enter course code (e.g., CS101): ");
            if (string.IsNullOrWhiteSpace(courseCode))
            {
                Console.WriteLine("Error: Course code cannot be empty.");
                return;
            }

            string courseName = GetValidInput("Enter course name: ");
            if (string.IsNullOrWhiteSpace(courseName))
            {
                Console.WriteLine("Error: Course name cannot be empty.");
                return;
            }

            int creditHours = GetValidIntInput("Enter credit hours: ");
            if (creditHours <= 0)
            {
                Console.WriteLine("Error: Credit hours must be positive.");
                return;
            }

            string description = GetValidInput("Enter course description: ");

            var course = new Course(id, courseCode, courseName, creditHours, description);
            
            // Optional: Assign instructor
            Console.Write("Assign instructor? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                var lecturers = service.GetAllLecturers();
                if (lecturers.Count > 0)
                {
                    Console.WriteLine("\nAvailable Lecturers:");
                    for (int i = 0; i < lecturers.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {lecturers[i].Name}");
                    }
                    
                    int choice = GetValidIntInput("Select lecturer number: ") - 1;
                    if (choice >= 0 && choice < lecturers.Count)
                    {
                        course.AssignInstructor(lecturers[choice]);
                    }
                }
            }

            service.AddCourse(course);
            Console.WriteLine($"\nCourse added successfully! ID: {id}");
        }

        /// <summary>
        /// Lists all courses
        /// </summary>
        static void ListCourses()
        {
            Console.WriteLine("\n========== ALL COURSES ==========");
            var courses = service.GetAllCourses();
            
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses found.");
                return;
            }

            foreach (var course in courses)
            {
                Console.WriteLine($"\nCourse Code: {course.CourseCode}");
                Console.WriteLine($"Name: {course.CourseName}");
                Console.WriteLine($"Credit Hours: {course.CreditHours}");
                Console.WriteLine($"Instructor: {(course.Instructor != null ? course.Instructor.Name : "Not Assigned")}");
                Console.WriteLine($"Enrollments: {course.GetEnrollmentCount()}");
            }
        }

        /// <summary>
        /// Enrolls a student in a course
        /// </summary>
        static void EnrollStudentInCourse()
        {
            Console.WriteLine("\n========== ENROLL STUDENT ==========");
            
            var students = service.GetAllStudents();
            var courses = service.GetAllCourses();

            if (students.Count == 0)
            {
                Console.WriteLine("No students available. Please add students first.");
                return;
            }

            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available. Please add courses first.");
                return;
            }

            // Display and select student
            Console.WriteLine("\nAvailable Students:");
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {students[i].Name} ({students[i].StudentNumber})");
            }
            int studentChoice = GetValidIntInput("Select student number: ") - 1;
            if (studentChoice < 0 || studentChoice >= students.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            // Display and select course
            Console.WriteLine("\nAvailable Courses:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {courses[i].CourseCode} - {courses[i].CourseName}");
            }
            int courseChoice = GetValidIntInput("Select course number: ") - 1;
            if (courseChoice < 0 || courseChoice >= courses.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            // Get term information
            int year = GetValidIntInput("Enter academic year: ");
            int semester = GetValidIntInput("Enter semester (1 or 2): ");
            if (semester < 1 || semester > 2)
            {
                Console.WriteLine("Invalid semester. Must be 1 or 2.");
                return;
            }

            var term = new Term(year, semester);
            string enrollmentId = service.GenerateId("ENR");
            var enrollment = new Enrollment(enrollmentId, students[studentChoice], 
                                           courses[courseChoice], term);
            
            service.AddEnrollment(enrollment);
            Console.WriteLine("\nStudent enrolled successfully!");
        }

        /// <summary>
        /// Assigns a grade to a student enrollment
        /// </summary>
        static void AssignGrade()
        {
            Console.WriteLine("\n========== ASSIGN GRADE ==========");
            
            var enrollments = service.GetAllEnrollments();
            if (enrollments.Count == 0)
            {
                Console.WriteLine("No enrollments found. Please enroll students first.");
                return;
            }

            Console.WriteLine("\nEnrollments:");
            for (int i = 0; i < enrollments.Count; i++)
            {
                var e = enrollments[i];
                string currentGrade = e.CourseGrade.HasValue ? e.CourseGrade.Value.ToString() : "Not Graded";
                Console.WriteLine($"{i + 1}. {e.Student.Name} - {e.Course.CourseCode} - Current Grade: {currentGrade}");
            }

            int choice = GetValidIntInput("Select enrollment number: ") - 1;
            if (choice < 0 || choice >= enrollments.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            Console.WriteLine("\nGrade Options:");
            Console.WriteLine("1. A");
            Console.WriteLine("2. B");
            Console.WriteLine("3. C");
            Console.WriteLine("4. D");
            Console.WriteLine("5. F");

            int gradeChoice = GetValidIntInput("Select grade: ");
            Grade grade = gradeChoice switch
            {
                1 => Grade.A,
                2 => Grade.B,
                3 => Grade.C,
                4 => Grade.D,
                5 => Grade.F,
                _ => Grade.F
            };

            enrollments[choice].AssignGrade(grade);
            Console.WriteLine($"\nGrade {grade} assigned successfully!");
        }

        /// <summary>
        /// Generates a student report (IReportable implementation)
        /// </summary>
        static void GenerateStudentReport()
        {
            Console.WriteLine("\n========== STUDENT REPORT ==========");
            
            var students = service.GetAllStudents();
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("\nStudents:");
            for (int i = 0; i < students.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {students[i].Name} ({students[i].StudentNumber})");
            }

            int choice = GetValidIntInput("Select student number: ") - 1;
            if (choice < 0 || choice >= students.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            // Demonstrates IReportable interface implementation
            Console.WriteLine("\n" + students[choice].GenerateReport());
        }

        /// <summary>
        /// Generates a course report (IReportable implementation)
        /// </summary>
        static void GenerateCourseReport()
        {
            Console.WriteLine("\n========== COURSE REPORT ==========");
            
            var courses = service.GetAllCourses();
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses found.");
                return;
            }

            Console.WriteLine("\nCourses:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {courses[i].CourseCode} - {courses[i].CourseName}");
            }

            int choice = GetValidIntInput("Select course number: ") - 1;
            if (choice < 0 || choice >= courses.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            // Demonstrates IReportable interface implementation
            Console.WriteLine("\n" + courses[choice].GenerateReport());
        }

        /// <summary>
        /// Demonstrates polymorphism with Person, Student, and Lecturer classes
        /// </summary>
        static void DemonstratePolymorphism()
        {
            Console.WriteLine("\n========== POLYMORPHISM DEMONSTRATION ==========");
            Console.WriteLine("This demonstrates polymorphism through the Person base class.\n");

            // Create a list of Person references
            List<Person> people = new List<Person>();

            // Add students and lecturers (both inherit from Person)
            var students = service.GetAllStudents();
            var lecturers = service.GetAllLecturers();

            people.AddRange(students);
            people.AddRange(lecturers);

            if (people.Count == 0)
            {
                Console.WriteLine("No people in the system. Add students and lecturers first.");
                return;
            }

            Console.WriteLine("Iterating through Person collection:");
            Console.WriteLine("(Notice how GetDetails() and GetRole() are polymorphic)\n");

            foreach (var person in people)
            {
                // Polymorphic method calls - different implementations based on actual type
                Console.WriteLine($"Role: {person.GetRole()}");
                Console.WriteLine($"Details: {person.GetDetails()}");
                Console.WriteLine();
            }
        }

        /// <summary>
        /// Demonstrates usage of default and parameterized constructors
        /// </summary>
        static void DemonstrateConstructors()
        {
            Console.WriteLine("\n========== CONSTRUCTOR DEMONSTRATION ==========");
            Console.WriteLine("This demonstrates default and parameterized constructors.\n");

            // Student constructors
            Console.WriteLine("1. Student - Default Constructor:");
            Student student1 = new Student();
            Console.WriteLine($"   Created student with ID: '{student1.Id}', Name: '{student1.Name}'");
            Console.WriteLine($"   (Empty values from default constructor)\n");

            Console.WriteLine("2. Student - Parameterized Constructor:");
            Student student2 = new Student("S001", "John Doe", "john@example.com", "2024001", "Computer Science");
            Console.WriteLine($"   {student2.GetDetails()}\n");

            // Course constructors
            Console.WriteLine("3. Course - Default Constructor:");
            Course course1 = new Course();
            Console.WriteLine($"   Created course with Code: '{course1.CourseCode}', Name: '{course1.CourseName}'");
            Console.WriteLine($"   (Empty values from default constructor)\n");

            Console.WriteLine("4. Course - Parameterized Constructor:");
            Course course2 = new Course("C001", "CS101", "Introduction to Programming", 3, "Basics of programming");
            Console.WriteLine($"   Course: {course2.CourseCode} - {course2.CourseName}");
            Console.WriteLine($"   Credit Hours: {course2.CreditHours}\n");

            // Enrollment with Term struct
            Console.WriteLine("5. Enrollment - Parameterized Constructor with Term struct:");
            Term term = new Term(2024, 1);
            Enrollment enrollment = new Enrollment("E001", student2, course2, term);
            Console.WriteLine($"   {enrollment.GetEnrollmentDetails()}");
            Console.WriteLine($"   Term uses struct: {term}\n");
        }

        /// <summary>
        /// Seeds initial data for demonstration purposes
        /// </summary>
        static void SeedInitialData()
        {
            // Add sample lecturers
            var lecturer1 = new Lecturer("L001", "Dr. Sarah Williams", "sarah.williams@usj.ac.ug", 
                                        "EMP001", "Computer Science", "Room 201");
            var lecturer2 = new Lecturer("L002", "Prof. James Brown", "james.brown@usj.ac.ug", 
                                        "EMP002", "Mathematics", "Room 305");
            service.AddLecturer(lecturer1);
            service.AddLecturer(lecturer2);

            // Add sample courses
            var course1 = new Course("C001", "CS101", "Introduction to Programming", 3, 
                                    "Fundamentals of programming using C#");
            var course2 = new Course("C002", "MATH201", "Calculus I", 4, 
                                    "Differential and integral calculus");
            course1.AssignInstructor(lecturer1);
            course2.AssignInstructor(lecturer2);
            service.AddCourse(course1);
            service.AddCourse(course2);

            // Add sample students
            var student1 = new Student("S001", "Alice Johnson", "alice.johnson@student.usj.ac.ug", 
                                      "2024001", "Computer Science");
            var student2 = new Student("S002", "Bob Smith", "bob.smith@student.usj.ac.ug", 
                                      "2024002", "Information Technology");
            service.AddStudent(student1);
            service.AddStudent(student2);

            // Add sample enrollments
            var term = new Term(2024, 1);
            var enrollment1 = new Enrollment("E001", student1, course1, term);
            enrollment1.AssignGrade(Grade.A);
            var enrollment2 = new Enrollment("E002", student1, course2, term);
            enrollment2.AssignGrade(Grade.B);
            var enrollment3 = new Enrollment("E003", student2, course1, term);
            
            service.AddEnrollment(enrollment1);
            service.AddEnrollment(enrollment2);
            service.AddEnrollment(enrollment3);
        }
    }
}
