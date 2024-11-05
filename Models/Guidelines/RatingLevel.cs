using System.Collections.Generic;
using WebAPIProject.Models.Rating;

namespace WebAPIProject.Models.Guidelines
{
    public class RatingLevel
    {
        public RatingCategory RatingCategory { get; set; }
        public List<RatingCriterion> Criteria { get; set; }
    }
}

