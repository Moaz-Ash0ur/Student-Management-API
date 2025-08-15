using Microsoft.AspNetCore.Identity;
using Student_BLL.DTOs;
using Student_DAL.Entities;
using System.Security.Claims;

namespace Student_BLL
{
    public interface IUserService
    {
        Task<IdentityResult> RegisterAsync(UserCreateDto dto);    
        Task<List<UserDTO>> GetAllUsersAsync();
        Task<ApplicationUser> LoginAsync(LoginDto dto);
        Task<object> CreateToken(ApplicationUser user);
        Task LogoutAsync();
        Task<ApplicationUser?> GetUserAsync(ClaimsPrincipal user);
    


    }

}
