using Possiable.Models;

namespace Possiable.Repository.Interfaces
{
    public interface IChildrenRepository : IRepository<Child>
    {
        Task<IEnumerable<Child>> GetParentChildren(string parentID);
    }
}