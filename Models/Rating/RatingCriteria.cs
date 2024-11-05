using System;
using WebAPIProject.Models.Guidelines;

namespace WebAPIProject.Models.Rating
{
    public class RatingCriterion
    {
        public string? Description { get; set; }
        public Condition? Conditions { get; set; }
        public string? ExplanationTemplate { get; set; }
    }
}
