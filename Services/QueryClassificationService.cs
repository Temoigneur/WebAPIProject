using WebAPIProject.Models.Query;

namespace WebAPIProject.Services
{
    public class QueryClassificationService : IQueryClassificationService
    {
        public string Classify(string query)
        {
            // Since the Classification is provided in the RatingRequest, this method may not be necessary
            // If needed, implement logic to validate or adjust the classification based on the query

            // For example, check if the query matches certain patterns
            return "Song Navigational"; // Placeholder
        }
    }

    public interface IQueryClassificationService
    {
        string Classify(string query);
    }
}
