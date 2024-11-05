using WebAPIProject.Models.Rating;

namespace WebAPIProject.Helpers
{
    public interface ICommentGenerator
    {
        string GenerateComment(RatingResult ratingResult, string query, ContentData outputContent, long playCount);
    }
}




