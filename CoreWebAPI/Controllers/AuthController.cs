using CoreWebAPI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace CoreWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IJwtService _jwtService;
        public AuthController(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(string username, string password)
        {
            if(username == "madhan" && password == "84288")
            {
                int userId = 1; 
                var token =  _jwtService.GenareteToken(userId,username);

                return Ok(new { token });
            }

            return Unauthorized();
        }
    }
}
