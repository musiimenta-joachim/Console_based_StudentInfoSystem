namespace SIMS.Models
{
    /// <summary>
    /// Structure representing an academic term
    /// </summary>
    public struct Term
    {
        /// <summary>
        /// The academic year (e.g., 2024)
        /// </summary>
        public int Year { get; set; }

        /// <summary>
        /// The semester (e.g., 1 for Semester 1, 2 for Semester 2)
        /// </summary>
        public int Semester { get; set; }

        /// <summary>
        /// Parameterized constructor for Term
        /// </summary>
        /// <param name="year">Academic year</param>
        /// <param name="semester">Semester number</param>
        public Term(int year, int semester)
        {
            Year = year;
            Semester = semester;
        }

        /// <summary>
        /// Returns a string representation of the term
        /// </summary>
        /// <returns>Formatted term string</returns>
        public override string ToString()
        {
            return $"Year {Year}, Semester {Semester}";
        }
    }
}
