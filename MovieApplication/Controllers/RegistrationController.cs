using Domain.Models.Enum;
using Infra.DTOs;
using Infra.Interface;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;

namespace MovieApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationController : ControllerBase
    {
        private readonly IAuthRepository _repo;
        private readonly IPasswordHasher _hasher;

        public RegistrationController(IAuthRepository repo, IPasswordHasher hasher)
        {
            _repo = repo;
            _hasher = hasher;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegistrationFormDto form)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (await _repo.FindByEmailAsync(form.Email) != null)
                return BadRequest("Email already registered");

            // ✅ USER must have username
            if (form.Role == UserRole.User && string.IsNullOrWhiteSpace(form.UserName))
                return BadRequest("Username is required for User");

            // ✅ Only one Admin allowed
            if (form.Role == UserRole.Admin)
            {
                var admin = await _repo.GetAdminAsync();
                if (admin != null)
                    return BadRequest("Only one Admin is allowed");
            }

            var hashedPassword = _hasher.Hash(form.Password);
            var user = await _repo.RegisterUserAsync(form, hashedPassword);

            return Ok($"{user.Role} registered successfully");
        }

    }
}
