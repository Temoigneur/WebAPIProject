using WebAPIProject.Models.Rating;
using WebAPIProject.Services;

namespace WebAPIProject.Helpers
{
    public class CommentGenerator : ICommentGenerator
    {
        public string GenerateComment(RatingResult ratingResult, string query, ContentData outputContent, long playCount)
        {
            // a. Write a concise point-form explanation of how the Output is relevant to the query
            string relevanceExplanation = ratingResult.OutputRelevanceExplanation;

            // b. State the popularity of the output, if known
            string popularityStatement = $"- Output has {playCount:N0} plays on Spotify.";

            // c. Write out the guideline which justifies query-output pair rating, and equate it to the associated rating
            string guidelineJustification = $"- {ratingResult.GuidelineMatched} = {ratingResult.Rating}";

            // Combine all parts into the comment
            return $"{relevanceExplanation}\n{popularityStatement}\n{guidelineJustification}";
        }
    }
}


