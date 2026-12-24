using Possiable.Models;

namespace Possiable.Repository.Interfaces
{
    public interface IUnitOfWork
    {
        IRepository<Child> Children { get; }
        IRepository<Test> Tests { get; }
        IRepository<Question> Questions { get; }
        IRepository<TestChildren> TestChildren { get; }
        IRepository<UserToken> Tokens { get; }
        Task<int> Commit();
    }
}
