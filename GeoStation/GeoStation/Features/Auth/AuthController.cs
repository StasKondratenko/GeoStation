using GeoStation.DTOs.Auth;
using GeoStation.Services;
using GeoStation.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

namespace GeoStation.Features.Auth {
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase {
        readonly IAuthService authService;

        public AuthController(IAuthService authService) {
            this.authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Registration(RegisterRequest request) {
            var result = await authService.RegisterUserAsync(request.Email, request.Password);
            if (!result.IsSuccess) {
                return BadRequest(new { message = result.ErrorMessage });
            }
            return Ok(new { token = result.Token, user = result.User });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request) {
            var result = await authService.LoginUserAsync(request.Email, request.Password);
            if (!result.IsSuccess) {
                return BadRequest(new { message = result.ErrorMessage });
            }
            return Ok(new { token = result.Token, user = result.User });
        }
 
        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin(GoogleLoginRequest request) {
            var result = await authService.LoginWithGoogleAsync(request.Credential);
            if (!result.IsSuccess) {
                return Unauthorized(new { message = result.ErrorMessage });
            }
            return Ok(new { token = result.Token, user = result.User });
        }
    }
}
