using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieBookingApi.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MovieName { get; set; }

        [Required]
        public string TheatreName { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public string SeatNumber { get; set; }

        [Required]
        public int TicketCount { get; set; }

        public DateTime BookedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("UserId")]
        public Users User { get; set; }
    }
}
