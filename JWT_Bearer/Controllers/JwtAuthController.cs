using JWT_Bearer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Bearer.Controllers
{
    [ApiController]
    [Route("api/JwtAuth")]
    public class JwtAuthController : BaseApiController {

        private readonly JwtTokenHelperService _jwtHelper;

        public JwtAuthController(JwtTokenHelperService jwtHelper) {
            _jwtHelper = jwtHelper;
        }

        [HttpPost("login")]
        public IActionResult Login(string username = "abc", string password = "1234") {
            // Normally DB check
            if (username == "abc" && password == "1234")
            {
                var token = _jwtHelper.GenerateJwtToken(username, "Admin");
                return Ok(new { token });
            }
            return Unauthorized();
        }
    }

}
