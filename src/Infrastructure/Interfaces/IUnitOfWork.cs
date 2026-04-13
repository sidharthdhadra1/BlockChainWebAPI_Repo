using System;
using System.Threading.Tasks;
using Persistence;

namespace Infrastructure.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        AppDbContext DbContext { get; }
        Task<int> SaveChangesAsync();
    }
}
