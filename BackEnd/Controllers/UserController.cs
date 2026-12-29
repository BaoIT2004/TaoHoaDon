using BackEnd.DTOs.Auth;
using BackEnd.Service;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        private void SetRefreshCookie(string refreshToken)
        {
            Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var result = await _userService.RegisterAsync(request);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            var response = await _userService.LoginAsync(request);

            if (response.StatusCode == 200 && response.Data != null)
            {
                SetRefreshCookie(response.Data.RefreshToken);// Lưu Refresh Token vào Cookie HttpOnly
                response.Data.RefreshToken = null!;  // Không trả Refresh Token trong JSON Response
            }
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (string.IsNullOrEmpty(refreshToken))
                return Unauthorized();

            var response = await _userService.RefreshAsync(refreshToken);
            if (response.StatusCode == 200 && response.Data != null)
            {
                SetRefreshCookie(response.Data.RefreshToken);
                response.Data.RefreshToken = null!;
            }
            return StatusCode(response.StatusCode, response);
        }

    }
}