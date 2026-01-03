using Domain.Models;
using Infra.DTOs;
using Infrastructure.DTOs;
using MovieBookingApi.Models;

namespace Infrastructure.Interface
{
    public interface IAuthRepository
    {
        Task AddUserAsync(Users user);
        Task<Users?> FindByEmailAsync(string email);
        Task SaveAsync();

        Task<string?> FindPassword(string mail);
        Task<Users?> FindByResetTokenAsync(string token);
        Task<Users> RegisterUserAsync(RegistrationFormDto form, string hashedPassword);
        Task<Users?> GetAdminAsync();
    }
}
