using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using WebAPIProject.Models.Rating;
using WebAPIProject.Services;

namespace WebAPIProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicController : ControllerBase
    {
        private readonly ISpotifyService _spotifyService;
        private readonly IGuidelinesService _guidelinesService;
        private readonly IRatingService _ratingService;
        private readonly ILogger<MusicController> _logger;

        public MusicController(
            ISpotifyService spotifyService,
            IGuidelinesService guidelinesService,
            IRatingService ratingService,
            ILogger<MusicController> logger)
        {
            _spotifyService = spotifyService;
            _guidelinesService = guidelinesService;
            _ratingService = ratingService;
            _logger = logger;
        }

        [HttpGet("playcount")]
        public async Task<IActionResult> GetPlayCount(string trackName, string artistName)
        {
            var playCount = await _spotifyService.GetPlayCountAsync(trackName, artistName);
            return Ok(playCount);
        }

        [HttpGet("getTopCities")]
        public async Task<IActionResult> GetTopCities(string artistId)
        {
            if (string.IsNullOrEmpty(artistId))
            {
                return BadRequest("Artist ID is required.");
            }

            try
            {
                var topCities = await _spotifyService.GetTopCitiesAsync(artistId);
                return Ok(topCities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top cities for artist ID: {ArtistId}", artistId);
                return NotFound(ex.Message);
            }
        }

        [HttpPost("rateContent")]
        public async Task<IActionResult> RateContent([FromBody] RatingRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.Query) || request.Output == null)
            {
                return BadRequest("Invalid request data.");
            }

            var playCountData = await _spotifyService.GetPlayCountAsync(request.Output.Title, request.Output.ArtistName);

            if (playCountData == null)
            {
                return NotFound("Play count not found for the given track.");
            }

            // Create a rating context with all necessary data
            var ratingContext = new RatingContext
            {
                Classification = request.Classification,
                Query = request.Query,
                Output = request.Output,
                PlayCount = playCountData.PlayCountValue,
                ReleaseDate = playCountData.ReleaseDate
            };

            // Use the context in the rating service
            var ratingResult = _ratingService.RateContent(ratingContext);

            _logger.LogInformation("RateContent: Query='{Query}', Rating='{Rating}', GuidelineMatched='{GuidelineMatched}'",
                request.Query, ratingResult.Rating, ratingResult.GuidelineMatched);

            return Ok(new RatingResponse
            {
                Rating = ratingResult.Rating,
                Comment = ratingResult.OutputRelevanceExplanation
            });
        }

    }
}
