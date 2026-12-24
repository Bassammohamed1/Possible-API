using Possiable.Data;
using Possiable.Models;
using Possiable.Repository.Interfaces;

namespace Possiable.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Children = new Repository<Child>(context);
            Tests = new Repository<Test>(context);
            Questions = new Repository<Question>(context);
            TestChildren = new Repository<TestChildren>(context);
            Tokens = new Repository<UserToken>(context);
        }

        public IRepository<Child> Children { get; private set; }
        public IRepository<Test> Tests { get; private set; }
        public IRepository<Question> Questions { get; private set; }
        public IRepository<TestChildren> TestChildren { get; private set; }
        public IRepository<UserToken> Tokens { get; private set; }

        public async Task<int> Commit()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task Dispose()
        {
            await _context.DisposeAsync();
        }
    }
}
