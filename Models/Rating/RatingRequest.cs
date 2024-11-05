namespace WebAPIProject.Models.Rating
{
    public class RatingRequest
    {
        public string Classification { get; set; } = string.Empty;
        public string Query { get; set; } = string.Empty;
        public ContentData Output { get; set; } = new ContentData();
    }
}

