using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using WebAPIProject.Models.Guidelines;
using WebAPIProject.Models.Music;
using WebAPIProject.Models.Rating;
using WebAPIProject.Services;

namespace WebAPIProject.Services
{
    public class GuidelinesService : IGuidelinesService
    {
        private readonly IDictionary<string, ClassificationGuidelines> _allGuidelines;
        private readonly ISpotifyService _spotifyService;
        private readonly IPopularityService _popularityService;

        public GuidelinesService(ISpotifyService spotifyService, IPopularityService popularityService)
        {
            _spotifyService = spotifyService;
            _popularityService = popularityService;
            _allGuidelines = LoadAllGuidelines();
        }

        private IDictionary<string, ClassificationGuidelines> LoadAllGuidelines()
        {
            var guidelines = new Dictionary<string, ClassificationGuidelines>();

            var basePath = AppDomain.CurrentDomain.BaseDirectory;
            var guidelinesPath = Path.Combine(basePath, "Models", "Guidelines");

            var classificationFiles = Directory.GetFiles(guidelinesPath, "*.json");

            foreach (var file in classificationFiles)
            {
                var jsonContent = File.ReadAllText(file);
                var classificationGuidelines = JsonSerializer.Deserialize<ClassificationGuidelines>(jsonContent);

                if (classificationGuidelines != null)
                {
                    guidelines[classificationGuidelines.Classification] = classificationGuidelines;
                }
            }

            return guidelines;
        }

        public ClassificationGuidelines GetGuidelinesForClassification(string classification)
        {
            if (_allGuidelines.TryGetValue(classification, out var guidelines))
            {
                return guidelines;
            }
            else
            {
                throw new Exception($"Guidelines for classification '{classification}' not found.");
            }
        }

        public async Task<RatingResult> EvaluateGuidelines(ClassificationGuidelines guidelines, string query, ContentData outputContent)
        {
            // Evaluate popularity
            var popularity = await _popularityService.EvaluateAsync(outputContent);

            // Obtain play count data
            var playCountData = await _spotifyService.GetPlayCountAsync(outputContent.Title, outputContent.ArtistName);

            // Step 3: Determine which guideline describes the relationship between the Query and the Output
            foreach (var ratingLevel in guidelines.RatingLevels)
            {
                foreach (var criterion in ratingLevel.Criteria)
                {
                    if (EvaluateCondition(criterion.Conditions, query, outputContent, playCountData))
                    {
                        // Generate explanation
                        var explanation = GenerateExplanation(criterion.ExplanationTemplate, query, outputContent);

                        return new RatingResult
                        {
                            Rating = ratingLevel.RatingCategory,
                            GuidelineMatched = criterion.Description,
                            OutputRelevanceExplanation = explanation,
                            Popularity = popularity

                        };
                    }
                }
            }

            // Default rating if no criteria matched
            return new RatingResult
            {
                Rating = RatingCategory.Unacceptable,
                GuidelineMatched = "No matching guideline found.",
                OutputRelevanceExplanation = "The output does not meet any of the guidelines.",
                Popularity = new PopularityData { PlayCount = popularity.PlayCount }

            };
        }

        // Method to Evaluate Conditions
        private bool EvaluateCondition(Condition conditions, string query, ContentData outputContent, PlayCount playCountData)
        {
            // Check OutputType
            if (conditions.OutputType != null && conditions.OutputType.Count > 0)
            {
                if (!conditions.OutputType.Contains(outputContent.Type))
                {
                    return false;
                }
            }

            // Check MatchType
            if (!string.IsNullOrEmpty(conditions.MatchType))
            {
                if (!MatchTypeSatisfied(conditions.MatchType, query, outputContent))
                {
                    return false;
                }
            }

            // Check Popularity
            if (conditions.Popularity != null && conditions.Popularity.Count > 0)
            {
                if (!PopularitySatisfied(conditions.Popularity, popularity))
                {
                    return false;
                }
            }

            // Check IntentMatch
            if (conditions.IntentMatch.HasValue)
            {
                if (!IntentMatchSatisfied(conditions.IntentMatch.Value, query, outputContent))
                {
                    return false;
                }
            }

            // Check Version
            if (conditions.Version != null && conditions.Version.Count > 0)
            {
                if (!VersionSatisfied(conditions.Version, outputContent))
                {
                    return false;
                }
            }

            // Check ArtistMatch
            if (!string.IsNullOrEmpty(conditions.ArtistMatch))
            {
                if (!ArtistMatchSatisfied(conditions.ArtistMatch, query, outputContent))
                {
                    return false;
                }
            }

            // Implement other condition checks as needed

            return true;
        }

        // Helper Methods

        private bool MatchTypeSatisfied(string matchType, string query, ContentData outputContent)
        {
            switch (matchType)
            {
                case "Exact":
                    return string.Equals(outputContent.Title, query, StringComparison.OrdinalIgnoreCase);
                case "Partial":
                    return outputContent.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
                // Add more cases as needed
                default:
                    return false;
            }
        }

        private bool PopularitySatisfied(List<string> popularityConditions, PopularityData popularity)
        {
            foreach (var condition in popularityConditions)
            {
                switch (condition)
                {
                    case "Very Popular":
                        if (popularity != null && popularity.IsVeryPopular)
                            return true;
                        break;
                    case "Popular":
                        if (!(popularity?.IsPopular ?? false))

                            return true;
                        break;
                    case "Unpopular":
                        if (popularity != null && popularity.IsUnpopular)
                            return true;
                        break;
                        // Add more cases as necessary
                }
            }
            return false;
        }

        private string GenerateExplanation(string template, string query, ContentData outputContent)
        {
            return template.Replace("{query}", query)
                           .Replace("{outputTitle}", outputContent.Title);
        }

        private bool IntentMatchSatisfied(bool intentMatch, string query, ContentData outputContent)
        {
            bool matches = outputContent.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                           outputContent.ArtistName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;

            return matches == intentMatch;
        }

        private bool VersionSatisfied(List<string> versions, ContentData outputContent)
        {
            if (versions == null || versions.Count == 0)
                return true; // No condition specified

            return versions.Contains(outputContent.Version);
        }

        private bool ArtistMatchSatisfied(string artistMatchCondition, string query, ContentData outputContent)
        {
            switch (artistMatchCondition)
            {
                case "Primary":
                    return string.Equals(outputContent.ArtistName, query, StringComparison.OrdinalIgnoreCase);
                case "Related":
                    return IsArtistRelated(query, outputContent.ArtistName);
                case "None":
                    return false;
                default:
                    return false;
            }
        }

        private bool IsArtistRelated(string queryArtist, string outputArtist)
        {
            // Implement logic to check if artists are related
            return false; // Placeholder implementation
        }
    }
}
