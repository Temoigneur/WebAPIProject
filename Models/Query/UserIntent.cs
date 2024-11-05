namespace WebAPIProject.Models.Query
{
    public class UserIntent
    {
        public bool IsPrimary { get; set; }
        public string ArtistId { get; set; }
        public string ArtistName { get; set; }
        public string TrackId { get; set; }
        public string AlbumId { get; set; }
        // Add other properties as needed
    }
}

