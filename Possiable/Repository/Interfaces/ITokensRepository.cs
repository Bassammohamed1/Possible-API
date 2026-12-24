using Possiable.Models;

namespace Possiable.Repository.Interfaces
{
    public interface ITokensRepository : IRepository<UserToken>
    {
        Task<UserToken> GetUserToken(string userID);
    }
}
