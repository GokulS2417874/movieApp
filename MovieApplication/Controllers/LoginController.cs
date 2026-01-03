using HospitalManagementAndAppointmentSystem;
using Infra.Interface;
using Infrastructure.DTOs;
using Infrastructure.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieBookingApi.Data;

namespace MovieApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly IAuthRepository _repo;
        private readonly IPasswordHasher _hash;
        private readonly AppDbContext _context;
        public readonly TokenGeneration _tok;
      //  public readonly IEmailSender _email;

        public LoginController(
            IAuthRepository repo,
            IPasswordHasher hash,
            AppDbContext context,
            TokenGeneration tok
           // IEmailSender email
            )
        {
            _repo = repo;
            _hash = hash;
            _context = context;
            _tok = tok;
           // _email = email;
        }

        // 🔐 LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromForm] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var passwordHash = await _repo.FindPassword(dto.Email);

            if (passwordHash == null)
                return BadRequest("Email Not Found");

            if (!_hash.Verify(dto.Password, passwordHash))
                return BadRequest("Enter Valid Password");

            var user = _context.Users.FirstOrDefault(x => x.Email == dto.Email);

            var token = _tok.GenerateJWT(user!);

            return Ok(new
            {
                Token = token,
                Role = user!.Role.ToString()
            });
        }

//        // 🔑 FORGOT PASSWORD
//        [HttpPost("forgot")]
//        public async Task<IActionResult> Forgot([FromForm] ForgotPasswordDto dto)
//        {
//            var user = await _repo.FindByEmailAsync(dto.Email);

//            if (user == null)
//                return NotFound();

//            user.ResetToken = Guid.NewGuid().ToString();
//            user.ResetTokenExpiry = DateTime.Now.AddMinutes(30);

//            await _repo.SaveAsync();

//            var resetLink = $"http://localhost:4200/reset-password?token={user.ResetToken}";
//            var body = $@"Dear User,

//Please click the link below to reset your password:

//{resetLink}

//This link will expire in 30 minutes.

//Movie Booking Team";

//            await _email.SendResetLinkAsync(user.Email, body);

//            return Ok(new
//            {
//                message = "Reset link sent to your email",
//                token = user.ResetToken
//            });
//        }

        // 🔁 RESET PASSWORD
        [HttpPost("reset")]
        public async Task<IActionResult> Reset([FromForm] ResetPasswordDto dto)
        {
            var user = await _repo.FindByResetTokenAsync(dto.Token);

            if (user == null || user.ResetTokenExpiry < DateTime.Now)
                return BadRequest("Invalid or expired token");

            user.PasswordHash = _hash.Hash(dto.NewPassword);
            user.ResetToken = null;
            user.ResetTokenExpiry = null;

            await _repo.SaveAsync();

            return Ok("Password updated successfully");
        }
    }
}
