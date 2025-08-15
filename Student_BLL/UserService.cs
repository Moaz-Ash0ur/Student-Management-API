using Humanizer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Student_BLL.DTOs;
using Student_DAL.Entities;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Student_BLL
{
    public class UserService : IUserService
    {

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        private readonly IConfiguration _configuration;

        public UserService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }


        public async Task<IdentityResult> RegisterAsync(UserCreateDto model)
        {

            var user = new ApplicationUser
            {
                Email = model.Email,
                UserName = model.Username,
                PhoneNumber = model.PhoneNumber                
            };

            return await _userManager.CreateAsync(user, model.Password);        
        }


        public async Task<List<UserDTO>> GetAllUsersAsync()
        {
              var appUser = _userManager.Users;


            return appUser.Select(uDto => new UserDTO
            {
                Username = uDto.UserName,
                Email = uDto.Email,
                PhoneNumber = uDto.PhoneNumber               
            }).ToList();
         
        }


        public async Task<ApplicationUser?> LoginAsync(LoginDto dto)
        {
            ApplicationUser userApp = await _userManager.FindByNameAsync(dto.userName);

            if (userApp != null && await _userManager.CheckPasswordAsync(userApp, dto.password))
            {
                return userApp;
            }

            return null;
        }


        public async Task<object> CreateToken(ApplicationUser user)
        {
            if (user == null)
                return null!;

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
           {
              new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
              new Claim(ClaimTypes.Name, user.UserName!),
              new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
           };

            if (roles.Any())
            {
                claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "User"));
            }

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

             var JWTtoken = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(20),
                signingCredentials: creds
            );

            return new
            {
                token = new JwtSecurityTokenHandler().WriteToken(JWTtoken),
                expiration = JWTtoken.ValidTo
            };

        }


        public async Task LogoutAsync() => await _signInManager.SignOutAsync();

        public async Task<ApplicationUser?> GetUserAsync(ClaimsPrincipal user)
        {
            return await _userManager.GetUserAsync(user);
        }


        //------------------------------------
        //public async Task<UserDTO?> LoginAsync2(LoginDto dto)
        //{
        //    var userApp = await _userManager.FindByNameAsync(dto.userName);

        //    if (userApp != null && await _userManager.CheckPasswordAsync(userApp, dto.password))
        //    {
        //        var roles = await _userManager.GetRolesAsync(userApp);

        //        var tokenData = await GetTokenAsync(userApp);

        //        return new UserDTO
        //        {
        //            Username = userApp.UserName!,
        //            Email = userApp.Email!,
        //          //  Roles = roles,
        //          //  Token = tokenData.token,
        //           // Expiration = tokenData.expiration
        //        };
        //    }

        //    return null;
        //}

        //public async Task<(string token, DateTime expiration)> GetTokenAsync(ApplicationUser user)
        //{
        //    var roles = await _userManager.GetRolesAsync(user);

        //    var claims = new List<Claim>
        //    {
        //       new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        //       new Claim(ClaimTypes.Name, user.UserName!),
        //       new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        //    };

        //    claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        //    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]!));
        //    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        //    var JWTtoken = new JwtSecurityToken(
        //        issuer: _configuration["JWT:Issuer"],
        //        audience: _configuration["JWT:Audience"],
        //        claims: claims,
        //        expires: DateTime.Now.AddMinutes(20),
        //        signingCredentials: creds
        //    );

        //    return (new JwtSecurityTokenHandler().WriteToken(JWTtoken), JWTtoken.ValidTo);
        //}




    }


}
