using GeoStation.DTOs.Auth;
using GeoStation.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoStation.Features.Auth {
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller {
        readonly IAuthService authService;

        public AuthController(IAuthService authService) {
            this.authService = authService;
        }
        [HttpPost("register")]
        public IActionResult Registration() {
            return View();
        }
        [HttpPost("login")]
        public IActionResult Login() {


            return View();
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin(GoogleLoginRequest request) {
            try {
                var result = await authService.LoginWithGoogleAsync(request.Credential);
                if(!result) {
                    return BadRequest(new { message = "Invalid Google credential." });
                }
                return Ok(result);
            } catch(Exception ex) {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
