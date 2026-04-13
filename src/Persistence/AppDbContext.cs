using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<BlockchainRecord> BlockchainRecords { get; set; }
    }
}
