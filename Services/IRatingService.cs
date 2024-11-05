using WebAPIProject.Models.Rating;

namespace WebAPIProject.Services
{
    public interface IRatingService
    {
        Task<RatingResult> RateContent(RatingContext context);
    }
}
