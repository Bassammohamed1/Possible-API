using Possiable.Models;

namespace Possiable.Repository.Interfaces
{
    public interface IQuestionsRepository : IRepository<Question>
    {
        IQueryable<Question> GetTestQuestions(int testID);
    }
}
