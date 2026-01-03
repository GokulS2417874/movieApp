using Domain.Models;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using MovieBookingApi.Data;
using MovieBookingApi.Models;

namespace Infrastructure.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _context;

        public MovieRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<List<Movie>> GetMoviesByMovieNameAsync(string movieName)
        {
            return await _context.Movies
                .Where(m => m.MovieName.Contains(movieName))
                .ToListAsync();
        }

    
        public async Task<List<Movie>> GetMoviesByTheatreNameAsync(string theatreName)
        {
            return await _context.Movies
                .Where(m => m.TheatreName.Contains(theatreName))
                .ToListAsync();
        }



        public async Task<Movie?> GetMovieAsync(string movieName, string theatreName)
        {
            return await _context.Movies
                .FirstOrDefaultAsync(m =>
                    m.MovieName == movieName &&
                    m.TheatreName == theatreName);
        }

        public async Task AddMovieAsync(Movie movie)
        {
            await _context.Movies.AddAsync(movie);
        }

        public Task UpdateMovieAsync(Movie movie)
        {
            _context.Movies.Update(movie);
            return Task.CompletedTask;
        }

        public Task DeleteMovieAsync(Movie movie)
        {
            _context.Movies.Remove(movie);
            return Task.CompletedTask;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
