using System.Collections.Generic;

namespace WebAPIProject.Models.Guidelines
{
    public class Condition
    {
        public List<string> OutputType { get; set; }
        public string MatchType { get; set; }
        public List<string> Popularity { get; set; }
        public bool? IntentMatch { get; set; }
        public bool? AllSongsMatchIntent { get; set; }
        public bool? IsMorePopularThanOriginal { get; set; }
        public List<string> Version { get; set; }
        public string AlbumType { get; set; }
        public List<string> PlaylistType { get; set; }
        public string Specificity { get; set; }
        public string Quality { get; set; }
        public bool? ContentExclusive { get; set; }
        public bool? ContentSpecificity { get; set; }
        public bool? IntentAmbiguous { get; set; }
        public string Relevance { get; set; }
        public string ArtistMatch { get; set; }
        public bool? FromCuratedAlbum { get; set; }
        public string CuratedBy { get; set; }
        public bool? LocationMatch { get; set; }
        public bool? ProducedBy { get; set; }
        // Add other properties as needed
    }
}
