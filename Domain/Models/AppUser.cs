using Domain.Models.Enum;
using MovieBookingApi.Models;

namespace Domain.Models
{
    public class AppUser : Users
    {
        public string UserName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
    }
}
