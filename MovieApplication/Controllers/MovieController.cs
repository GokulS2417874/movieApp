using Domain.Models;
using Domain.Models.Enum;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieBookingApi.Models;

namespace MovieApplication.Controllers
{
    [Route("api/moviebooking")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieRepository _repo;

        public MovieController(IMovieRepository repo)
        {
            _repo = repo;
        }

  
        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var movies = await _repo.GetAllMoviesAsync();
            return Ok(movies);
        }

        [HttpGet("search/movie/{movieName}")]
        [Authorize]
        public async Task<IActionResult> SearchByMovie(string movieName)
        {
            var result = await _repo.GetMoviesByMovieNameAsync(movieName);

            if (!result.Any())
                return NotFound("No theatres found for this movie");

            return Ok(result);
        }

        [HttpGet("search/theatre/{theatreName}")]
        [Authorize]
        public async Task<IActionResult> SearchByTheatre(string theatreName)
        {
            var result = await _repo.GetMoviesByTheatreNameAsync(theatreName);

            if (!result.Any())
                return NotFound("No movies found for this theatre");

            return Ok(result);
        }


        [HttpPost("add")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add([FromBody] Movie movie)
        {
            movie.AvailableTickets = movie.TotalTickets;
            movie.Status = MovieStatus.AVAILABLE;

            await _repo.AddMovieAsync(movie);
            await _repo.SaveAsync();

            return Ok("Movie added successfully");
        }

       
        [HttpDelete("delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string movieName, string theatreName)
        {
            var movie = await _repo.GetMovieAsync(movieName, theatreName);
            if (movie == null)
                return NotFound("Movie not found");

            await _repo.DeleteMovieAsync(movie);
            await _repo.SaveAsync();

            return Ok("Movie deleted successfully");
        }
    }
}
