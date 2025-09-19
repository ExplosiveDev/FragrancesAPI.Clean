using AutoMapper;
using Fragrances.API.Contracts.User;
using Fragrances.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Fragrances.API.Controllers
{
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] RegisterUserRequest data)
        {
            await _userService.Register(data.UserName, data.Email, data.Password);

            return Ok();
        }

        [HttpPost("login")]
        public async Task<ActionResult<string>> Login([FromBody] LoginUserRequest data)
        {
            var token = await _userService.Login(data.Email, data.Password);

            return Ok(token);
        }

    }
}
