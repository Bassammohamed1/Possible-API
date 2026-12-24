using Possiable.DTOs;
using Possiable.Helpers;

namespace Possiable.Services.Interfaces
{
    public interface ISpecialistsService
    {
        Task<List<TestDTO>> GetChildTests(int childID);
        Task<Result> CreateTest(CreateTestDTO data);
    }
}
