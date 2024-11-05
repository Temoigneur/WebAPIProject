namespace WebAPIProject.Models.Music
{
    public class TrackSearchResponse
    {
        public TrackData Data { get; set; }
    }

    public class TrackData
    {
        public SearchV2 SearchV2 { get; set; }
    }

    public class SearchV2
    {
        public Tracks Tracks { get; set; }
    }

    public class Tracks
    {
        public List<TrackItem> Items { get; set; }
    }

    public class TrackItem
    {
        public TrackDetail Data { get; set; }
    }

    public class TrackDetail
    {
        public string Name { get; set; }
        public string Uri { get; set; }
        public TrackUnion TrackUnion { get; set; }
        public ArtistList Artists { get; set; }
    }

    public class TrackUnion
    {
        public long? Playcount { get; set; }
        public AlbumOfTrack AlbumOfTrack { get; set; }
    }

    public class AlbumOfTrack
    {
        public ReleaseDate Date { get; set; }
    }

    public class ReleaseDate
    {
        public string IsoString { get; set; }
    }

    public class ArtistList
    {
        public List<ArtistItem> Items { get; set; }
    }

    public class ArtistItem
    {
        public ArtistProfile Profile { get; set; }
    }

}
