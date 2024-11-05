using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebAPIProject.Models.Music;
using SpotifyPrivate;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using SpotifyAPI.Web;



namespace WebAPIProject.Services
{
    public class SpotifyService : ISpotifyService
    {
        private readonly SpotifyClient _spotifyClient;
        private readonly HttpClient _httpClient;
        private readonly string _accessToken;


        public SpotifyService(SpotifyClient spotifyClient)
        {
            _spotifyClient = httpClient;
            _accessToken = accessToken;
        }

        public async Task<SearchResponse> GetSearchResultsAsync(string searchTerm, SearchRequest.Types type)
        {
            var encodedQuery = Uri.EscapeDataString(searchTerm);
            var url = $"https://api.spotify.com/v1/search?q={encodedQuery}&type=track";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var searchResult = JsonConvert.DeserializeObject<SearchResult>(json);

            return searchResult;
        }

        public async Task<PlayCount> GetPlayCountAsync(string trackName, string artistName)
        {
            var searchRequest = new SearchRequest(SearchRequest.Types.Track, $"{trackName} artist:{artistName}");
            var searchResponse = await _spotifyClient.Search.Item(searchRequest);

            if (searchResponse.Tracks == null || searchResponse!.Tracks.Items.Any())
            {
                throw new Exception($"No matching track found for '{trackName}' by '{artistName}'.");
            }

            var track = searchResponse.Tracks.Items.FirstOrDefault(t =>
                string.Equals(t.Name, trackName, StringComparison.OrdinalIgnoreCase) &&
                t.Artists.Any(a => string.Equals(a.Name, artistName, StringComparison.OrdinalIgnoreCase)));

            if (track == null)
            {
                throw new Exception($"No exact match found for '{trackName}' by '{artistName}'.");
            }

            // Note: The Spotify API does not provide play count directly.
            // Using 'Popularity' as a placeholder (0 to 100).
            int popularity = track.Popularity;

            string releaseDate = track.Album.ReleaseDate;

            return new PlayCount
            {
                PlayCountValue = popularity, // This is popularity, not actual play count
                ReleaseDate = releaseDate
            };
        }

        public async Task<long> GetFollowerCountAsync(string artistName)
        {
            var searchRequest = new SearchRequest(SearchRequest.Types.Artist, artistName);
            var searchResponse = await _spotifyClient.Search.Item(searchRequest);

            var artist = searchResponse!.Artists.Items.FirstOrDefault(a =>
                string.Equals(a.Name, artistName, StringComparison.OrdinalIgnoreCase));

            if (artist == null)
            {
                throw new Exception($"No artist found with the name: {artistName}");
            }

            long followerCount = artist.Followers.Total;

            return followerCount;
        }

        public async Task<AlbumData> GetAlbumAsync(string albumName, string artistName)
        {
            var searchRequest = new SearchRequest(SearchRequest.Types.Album, $"{albumName} artist:{artistName}");
            var searchResponse = await _spotifyClient.Search.Item(searchRequest);

            var album = searchResponse!.Albums.Items.FirstOrDefault(a =>
                string.Equals(a.Name, albumName, StringComparison.OrdinalIgnoreCase) &&
                a.Artists.Any(ar => string.Equals(ar.Name, artistName, StringComparison.OrdinalIgnoreCase)));

            if (album == null)
            {
                throw new Exception($"Album '{albumName}' by '{artistName}' not found.");
            }

            return new AlbumData
            {
                ReleaseDate = album.ReleaseDate
                // Map other properties as needed
            };
        }

        public async Task<List<CityData>> GetTopCitiesAsync(string artistId)
        {
            // The Spotify API does not provide top cities data publicly.
            throw new NotImplementedException("GetTopCitiesAsync is not implemented because the Spotify API does not provide this data.");
        }
    }
}
