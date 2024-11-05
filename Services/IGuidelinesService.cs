using WebAPIProject.Models.Guidelines;
using WebAPIProject.Models.Rating;

namespace WebAPIProject.Services
{
    public interface IGuidelinesService
    {
        ClassificationGuidelines GetGuidelinesForClassification(string classification);
        Task<RatingResult> EvaluateGuidelines(ClassificationGuidelines guidelines, string query, ContentData outputContent);
    }
}


