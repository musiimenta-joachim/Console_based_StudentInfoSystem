namespace SIMS.Models
{
    /// <summary>
    /// Abstract base class representing a person in the university system
    /// Demonstrates inheritance and polymorphism principles
    /// </summary>
    public abstract class Person
    {
        // Private fields (encapsulation)
        private string id;
        private string name;
        private string email;

        /// <summary>
        /// Unique identifier for the person
        /// </summary>
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        /// <summary>
        /// Full name of the person
        /// </summary>
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        /// <summary>
        /// Email address of the person
        /// </summary>
        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        protected Person()
        {
            id = string.Empty;
            name = string.Empty;
            email = string.Empty;
        }

        /// <summary>
        /// Parameterized constructor
        /// </summary>
        /// <param name="id">Person's unique identifier</param>
        /// <param name="name">Person's name</param>
        /// <param name="email">Person's email</param>
        protected Person(string id, string name, string email)
        {
            this.id = id;
            this.name = name;
            this.email = email;
        }

        /// <summary>
        /// Virtual method to display person information
        /// Can be overridden by derived classes to demonstrate polymorphism
        /// </summary>
        /// <returns>String containing person details</returns>
        public virtual string GetDetails()
        {
            return $"ID: {Id}, Name: {Name}, Email: {Email}";
        }

        /// <summary>
        /// Virtual method to get person's role
        /// Must be overridden by derived classes
        /// </summary>
        /// <returns>Role description</returns>
        public virtual string GetRole()
        {
            return "Person";
        }
    }
}
