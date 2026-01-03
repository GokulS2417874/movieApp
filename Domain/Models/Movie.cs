using Domain.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace MovieBookingApi.Models
{
    public class Movie
    {
        public string MovieName { get; set; } = null!;
        public string TheatreName { get; set; } = null!;
        public int TotalTickets { get; set; }
        public int AvailableTickets { get; set; }

        // 🔥 ENUM instead of string
        public MovieStatus Status { get; set; } = MovieStatus.AVAILABLE;
    }

}
