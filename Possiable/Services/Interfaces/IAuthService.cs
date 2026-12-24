using Possiable.DTOs;
using Possiable.Models;

namespace Possiable.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthModel> Register(UserDTO data);
        Task<AuthModel> Login(LoginDTO data);
        Task<AuthModel> Update(AppUser user, UserDTO data);
    }
}
