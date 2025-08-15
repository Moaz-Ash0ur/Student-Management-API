using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Student_BLL;
using Student_BLL.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly IUserService _userService;

        public IConfiguration _configuration;

        public AccountController(IUserService userService ,IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }


        [HttpPost("Register")]
        public async Task<IActionResult> RegisterNewUser(UserCreateDto dto)
        {

            var result =  await _userService.RegisterAsync(dto);

            if (result.Succeeded) { 
                
              return Ok("Successed");  
                
            }

            foreach (var item in result.Errors)
            {
                ModelState.AddModelError("",item.Description);
            }

            return BadRequest(ModelState);
        }


        [HttpPost("Login")]
        public async Task<IActionResult> LoginUser(LoginDto dto)
        {
            var user = await _userService.LoginAsync(dto);

            if (user != null)
            {
                var token = await _userService.CreateToken(user);

                return Ok(token);
            }

            return Unauthorized("Invalid Username or Password");
        }


        [HttpGet("Users")]
        public async Task<ActionResult<IEnumerable<UserDTO>>> GetAllUsers()
        {

          return Ok(await _userService.GetAllUsersAsync());   
            
        }



    }
}
