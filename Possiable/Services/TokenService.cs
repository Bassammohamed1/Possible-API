using Possiable.Repository.Interfaces;
using Possiable.Services.Interfaces;

namespace Possiable.Services
{
    public class TokenService : ITokenService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TokenService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task InvalidateToken(string userID)
        {
            var token = await _unitOfWork.Tokens.GetByPredicate(ut => ut.UserId == userID);

            if (token != null)
            {
                _unitOfWork.Tokens.Delete(token);
                await _unitOfWork.Commit();
            }
        }
    }
}
