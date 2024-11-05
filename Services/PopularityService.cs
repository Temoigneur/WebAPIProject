using System;
using System.Threading.Tasks;
using WebAPIProject.Models.Rating;
using WebAPIProject.Services;

namespace WebAPIProject.Services
{
    public class PopularityService : IPopularityService
    {
        // Updated Thresholds
        private const long VeryPopularThreshold = 10_000_000;
        private const long ModeratelyPopularThreshold = 1_000_000;
        private const long UnpopularThreshold = 0;

        private readonly ISpotifyService _spotifyService;

        public PopularityService(ISpotifyService spotifyService)
        {
            _spotifyService = spotifyService ?? throw new ArgumentNullException(nameof(spotifyService));
        }

        public PopularityData Evaluate(long playCount)
        {
            string category;
            if (playCount >= VeryPopularThreshold)
                category = "Very Popular";
            else if (playCount >= ModeratelyPopularThreshold)
                category = "Popular";
            else
                category = "Unpopular";

            return new PopularityData
            {
                PlayCount = playCount,
                PopularityCategory = category
            };
        }

        public async Task<PopularityData> EvaluateAsync(ContentData content)
        {
            if (content == null)
                throw new ArgumentNullException(nameof(content));

            if (content.Type == "Song" || content.Type == "Track")
            {
                var playCountData = await _spotifyService.GetPlayCountAsync(content.Title, content.ArtistName);
                var popularityCategory = GetPopularityCategory(playCountData.PlayCountValue);

                return new PopularityData
                {
                    PlayCount = playCountData.PlayCountValue,
                    PopularityCategory = popularityCategory
                };
            }
            else if (content.Type == "Artist")
            {
                var followerCount = await _spotifyService.GetFollowerCountAsync(content.ArtistName);
                var popularityCategory = GetPopularityCategory(followerCount);

                return new PopularityData
                {
                    PlayCount = followerCount,
                    PopularityCategory = popularityCategory
                };
            }
            // Handle Album or other content types if needed

            return new PopularityData
            {
                PlayCount = 0,
                PopularityCategory = "Unknown"
            };
        }

        private string GetPopularityCategory(long count)
        {
            if (count >= VeryPopularThreshold)
                return "Very Popular";
            else if (count >= ModeratelyPopularThreshold)
                return "Popular";
            else
                return "Unpopular";
        }
    }

    public interface IPopularityService
    {
        Task<PopularityData> EvaluateAsync(ContentData content);
    }

    public class PopularityData
    {
        public long PlayCount { get; set; }
        public string PopularityCategory { get; set; } = string.Empty;

        public bool IsVeryPopular => PopularityCategory == "Very Popular";
        public bool IsModeratelyPopular => PopularityCategory == "Popular";
        public bool IsUnpopular => PopularityCategory == "Unpopular";
        public bool IsUnknown => PopularityCategory == "Unknown";
    }
}
