using Domain.Models;
using MovieBookingApi.Models;

namespace Infrastructure.Interface
{
    public interface IMovieRepository
    {
        Task<List<Movie>> GetAllMoviesAsync();

        Task<List<Movie>> GetMoviesByMovieNameAsync(string movieName);
        Task<List<Movie>> GetMoviesByTheatreNameAsync(string theatreName);
      
        Task<Movie?> GetMovieAsync(string movieName, string theatreName);
        Task AddMovieAsync(Movie movie);
        Task UpdateMovieAsync(Movie movie);
        Task DeleteMovieAsync(Movie movie);
        Task SaveAsync();
    }
}
