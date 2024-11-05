using SpotifyPrivate;



namespace WebAPIProject.Models.Music
{
    public class ArtistResponse
    {
        public ArtistData Data { get; set; }
    }

    public class ArtistData
    {
        public ArtistUnion ArtistUnion { get; set; }
    }

    public class ArtistUnion
    {
        public ArtistStats Stats { get; set; }
    }

    public class ArtistStats
    {
        public int? WorldRank { get; set; }
        public TopCities TopCities { get; set; }
    }

    public class TopCities
    {
        public List<CityItem> Items { get; set; }
    }

    public class CityItem
    {
        public string City { get; set; }
        public string Country { get; set; }
        public int? NumberOfListeners { get; set; }
    }

    public class ArtistProfile
    {
        public string Name { get; set; }
    }
}
