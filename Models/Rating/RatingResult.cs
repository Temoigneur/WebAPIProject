using WebAPIProject.Services;

namespace WebAPIProject.Models.Rating
{
    public class RatingResult
    {
        public RatingCategory Rating { get; set; }
        public string GuidelineMatched { get; set; }
        public string OutputRelevanceExplanation { get; set; }
        public long PlayCount { get; set; }
        public PopularityData Popularity { get; set; }
    }
}
