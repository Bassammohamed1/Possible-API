using Possiable.DTOs;
using Possiable.Helpers;
using Possiable.Models;

namespace Possiable.Services.Interfaces
{
    public interface IChildrenService
    {
        Task<IEnumerable<Child>> GetAllChildren();
        Task<Child> GetChildById(int id);
        Task<IEnumerable<Child>> GetChildrenByParentId(string id);
        Task<Result> AddChild(ChildDTO data);
        Task<Result> UpdateChild(Child child, ChildDTO data);
        Task<Result> DeleteChild(Child child);
        Task<int> SaveChanges();
    }
}
