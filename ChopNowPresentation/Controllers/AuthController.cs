using ChopNowApplication.Service.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.DTO;

namespace ChopNowPresentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILoginService _logiService;
        public AuthController(ILoginService logiService)
        {
            _logiService = logiService;
        }
        [HttpPost("login")]
        public async Task<IActionResult> UserLogin([FromBody] LoginDto loginDto)
        {
            try
            {
                var response = await _logiService.Login(loginDto);
                if (string.IsNullOrEmpty(response.Data))
                {
                    return BadRequest("Token is null");
                }
                Response.Cookies.Append(
                    "token",
                    response.Data,

                    new CookieOptions
                    {
                        HttpOnly = true,
                        Secure = true,
                        SameSite = SameSiteMode.None,
                        Expires = DateTime.UtcNow.AddHours(2)
                    });
                if (response.StatusCode == StatusCodes.Status200OK)
                {
                    return Ok("token sent");
                }
                return BadRequest(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
