using System;
using System.Threading.Tasks;
using WebAPIProject.Models.Rating;

namespace WebAPIProject.Services
{
    public class RecencyService : IRecencyService
    {
        private readonly ISpotifyService _spotifyService;

        public RecencyService(ISpotifyService spotifyService)
        {
            _spotifyService = spotifyService;
        }

        public async Task<RecencyData> EvaluateAsync(ContentData content)
        {
            DateTime releaseDate = DateTime.MinValue;

            if (content.Type == "Song" || content.Type == "Track")
            {
                var playCountData = await _spotifyService.GetPlayCountAsync(content.Title, content.ArtistName);
                if (DateTime.TryParse(playCountData.ReleaseDate, out releaseDate))
                {
                    // releaseDate is set
                }
            }
            else if (content.Type == "Album")
            {
                var albumData = await _spotifyService.GetAlbumAsync(content.Title, content.ArtistName);
                if (DateTime.TryParse(albumData.ReleaseDate, out releaseDate))
                {
                    // releaseDate is set
                }
            }
            // Handle other content types if needed

            if (releaseDate != DateTime.MinValue)
            {
                return new RecencyData
                {
                    ReleaseDate = releaseDate,
                    IsRecent = (DateTime.UtcNow - releaseDate).TotalDays <= 180 // Adjust threshold as needed
                };
            }

            return new RecencyData
            {
                ReleaseDate = DateTime.MinValue,
                IsRecent = false
            };
        }
    }

    public interface IRecencyService
    {
        Task<RecencyData> EvaluateAsync(ContentData content);
    }

    public class RecencyData
    {
        public DateTime ReleaseDate { get; set; }
        public bool IsRecent { get; set; }
    }
}
