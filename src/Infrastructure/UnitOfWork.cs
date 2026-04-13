using System.Threading.Tasks;
using Infrastructure.Interfaces;
using Persistence;

namespace Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        public AppDbContext DbContext { get; }

        public UnitOfWork(AppDbContext dbContext)
        {
            DbContext = dbContext;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await DbContext.SaveChangesAsync();
        }

        public void Dispose()
        {
            DbContext?.Dispose();
        }
    }
}
