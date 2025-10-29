namespace SIMS.Interfaces
{
    /// <summary>
    /// Interface for classes that can generate reports
    /// </summary>
    public interface IReportable
    {
        /// <summary>
        /// Generates a formatted report for the implementing class
        /// </summary>
        /// <returns>A string containing the formatted report</returns>
        string GenerateReport();
    }
}
