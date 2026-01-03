using Domain.Models;
using Domain.Models.Enum;
using Infra.DTOs;
using Infrastructure.Interface;
using Microsoft.EntityFrameworkCore;
using MovieBookingApi.Data;
using MovieBookingApi.Models;

namespace Infrastructure.Repository
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddUserAsync(Users user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<Users?> FindByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Email == email);
        }

        public async Task<string?> FindPassword(string mail)
        {
            return await _context.Users
                .Where(x => x.Email == mail)
                .Select(x => x.PasswordHash)
                .FirstOrDefaultAsync();
        }

        public async Task<Users?> GetAdminAsync()
        {
            return await _context.Users
                .FirstOrDefaultAsync(x => x.Role == UserRole.Admin);
        }

        public async Task<Users?> FindByResetTokenAsync(string token)
        {
            // Placeholder for future reset-token implementation
            return null;
        }

        public async Task<Users> RegisterUserAsync(RegistrationFormDto form, string hashedPassword)
        {
            Users user = form.Role switch
            {
                UserRole.Admin => new Admin
                {
                    Email = form.Email,
                    PasswordHash = hashedPassword,
                    Role = UserRole.Admin
                },

                UserRole.User => new AppUser
                {
                    Email = form.Email,
                    PasswordHash = hashedPassword,
                    UserName = form.UserName!,   // only user needs username
                    PhoneNumber = form.PhoneNumber ?? "",
                    Role = UserRole.User
                },


                _ => throw new ArgumentException("Invalid role")
            };

            await AddUserAsync(user);
            await SaveAsync();

            return user;
        }
    }
}
