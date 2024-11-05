namespace WebAPIProject.Models.Rating
{
    public class PopularityData
  {
    public int PlayCount { get; set; }
    public string PopularityCategory { get; set; } = string.Empty;

    public bool IsVeryPopular => PopularityCategory == "Very Popular";
    public bool IsPopular => PopularityCategory == "Popular";
    public bool IsUnpopular => PopularityCategory == "Unpopular";
    public bool IsUnknown => PopularityCategory == "Unknown";
  }
}


