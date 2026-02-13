using AIAgentCustomer.Dtos;
using AIAgentCustomer.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AIAgentCustomer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IUsers _user;
        public UsersController(IUsers user, IHttpContextAccessor contextAccessor)
        {
            _user = user;
            _contextAccessor = contextAccessor;
        }

        [HttpPost("CreateCustomer")]
        public async Task<IActionResult> CreateUser(UserRegistrationDto users)
        {
            var Res= await _user.CreateUser(users);

            if(Res.IsSuccess == true)
            {
                return Ok(Res);
            }
            else
                { return BadRequest(Res); }
            

        }

        [HttpGet("GetUser")]
        public async Task<IActionResult> GetUser([FromQuery] string Email)
        {
            var Res = await _user.GetUser(Email);

            if (Res.IsSuccess == true)
            {
                return Ok(Res);
            }
            else
            { return BadRequest(Res); }


        }
    }
}
