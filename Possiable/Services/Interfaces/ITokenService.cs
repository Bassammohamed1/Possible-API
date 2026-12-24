
namespace Possiable.Services.Interfaces
{
    public interface ITokenService
    {
        Task InvalidateToken(string userID);
    }
}