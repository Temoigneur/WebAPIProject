using SpotifyAPI.Web;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAPIProject.Models;
using WebAPIProject.Models.Music;
using WebAPIProject.Models.Rating;
using WebAPIProject.Services;

namespace WebAPIProject.Services
{
    public interface ISpotifyService
    {
        Task<PlayCount> GetPlayCountAsync(string trackName, string artistName);
        Task<long> GetFollowerCountAsync(string artistName);
        Task<AlbumData> GetAlbumAsync(string albumName, string artistName);
        Task<List<CityData>> GetTopCitiesAsync(string artistId);
        Task<SearchResponse> GetSearchResultsAsync(string searchTerm, SearchRequest.Types type);
    }
}


