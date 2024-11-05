using WebAPIProject.Helpers;
using WebAPIProject.Models.Rating;
using WebAPIProject.Services;

namespace WebAPIProject.Services
{
    public class RatingService : IRatingService
    {
        private readonly IGuidelinesService _guidelinesService;
        private readonly ICommentGenerator _commentGenerator;

        public RatingService(
            IGuidelinesService guidelinesService,
            ICommentGenerator commentGenerator)
        {
            _guidelinesService = guidelinesService ?? throw new ArgumentNullException(nameof(guidelinesService));
            _commentGenerator = commentGenerator ?? throw new ArgumentNullException(nameof(commentGenerator));
        }

        public async Task<RatingResult> RateContent(RatingContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var classification = context.Classification;
            var guidelines = _guidelinesService.GetGuidelinesForClassification(classification);

            var ratingResult = await _guidelinesService.EvaluateGuidelinesAsync(guidelines, context.Query, context.Output);

            var comment = await _commentGenerator.GenerateCommentAsync(ratingResult, context.Query, context.Output, context.PlayCount);

            ratingResult.OutputRelevanceExplanation = comment;

            return ratingResult;
        }
    }
}



