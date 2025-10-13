using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HotelBooking.Infrastructure.Identity;
using HotelBooking.Shared.Dto;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;


namespace HotelBooking.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
   private readonly UserManager<ApplicationUser> _userManager;
   private readonly IConfiguration _configuration;

   public AuthController(UserManager<ApplicationUser> userManager, IConfiguration configuration)
   {
      _userManager = userManager;
      _configuration = configuration;
   }

   [HttpPost("register")]
   public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
   {
      if(!ModelState.IsValid)
         return BadRequest(ModelState);

      if(await _userManager.FindByEmailAsync(registerDto.Email) != null)
         return BadRequest("Email is already taken");
      
      var user = new ApplicationUser
      {
         FirstName = registerDto.FirstName,
         LastName = registerDto.LastName,
         Email = registerDto.Email,
         UserName = registerDto.Email,
      };
      
      var result = await _userManager.CreateAsync(user, registerDto.Password);
      if (!result.Succeeded)
      {
         return BadRequest(result.Errors);
      }
      return Ok(new {message = "Регистрация прошла успешно"});
   }

   [HttpPost("login")]
   public async Task<IActionResult> Login([FromBody] LoginDto dto)
   {
      var user = await _userManager.FindByEmailAsync(dto.Email);
      if(user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
         return Unauthorized();
      var claims = new[]
      {
         new Claim(JwtRegisteredClaimNames.Sub, user.Email),
         new Claim("firstName", user.FirstName ?? string.Empty),
         new Claim("lastName", user.LastName ?? string.Empty),
         new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
      };
      
      var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
      var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
      var token = new JwtSecurityToken(
         issuer: _configuration["JWT:Issuer"],
         audience: _configuration["JWT:Audience"],
         claims: claims,
         expires: DateTime.UtcNow.AddHours(1),
         signingCredentials: creds);
      return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
   }
   
   
}