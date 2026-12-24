using Possiable.Models;

namespace Possiable.Repository.Interfaces
{
    public interface ITestChildrenRepoository : IRepository<TestChildren>
    {
        IQueryable<int> GetChildTestIDs(int childID);
    }
}
