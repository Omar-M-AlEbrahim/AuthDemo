using AuthDemo.Config;
using AuthDemo.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly JwtTokenService _jwtService;

        public AuthController(UserManager<IdentityUser> userManager, JwtTokenService jwtService)
        {
            _userManager = userManager;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _userManager.FindByNameAsync(dto.UserName);
            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized();

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, user.UserName!) };
            claims.AddRange(await _userManager.GetClaimsAsync(user));

            var token = _jwtService.GenerateToken(claims);
            return Ok(new { token });
        }
    }
}
