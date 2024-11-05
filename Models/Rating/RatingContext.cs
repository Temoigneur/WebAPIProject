using WebAPIProject.Models.Query;
using WebAPIProject.Services;

namespace WebAPIProject.Models.Rating
{
    public class RatingContext
    {
        public string Classification { get; set; }
        public string Query { get; set; }
        public ContentData Output { get; set; }
        public long PlayCount { get; set; }
        public string ReleaseDate { get; set; }
        // Add other properties as needed
    }
}

