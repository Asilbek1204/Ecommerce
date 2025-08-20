using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using WebApi.Data.Repositories;
using WebApi.Logic.Service;
using WebApi.Shared.DTO;

namespace ECommerceApi1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(UserService userService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> SignUp(UserCreateDto userCreateDto)
        {
            var user = await userService.CreateUserAsync(userCreateDto);
            return Ok(user);            
        }
        [HttpPost("login")]

        public async Task<IActionResult> Login(UserLoginDto userLoginDto)
        {
            return Ok(await userService.LoginAsync(userLoginDto));
        }

        [Authorize]
        [HttpGet("profile")]

        public async Task<IActionResult> GetProfile()
        {
            var user = await userService.GetProfileAsync();
            return Ok(user);
        }
          
                



























        }
}
