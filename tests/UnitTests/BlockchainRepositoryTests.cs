using System;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Xunit;

namespace UnitTests
{
    public class BlockchainRepositoryTests
    {
        private AppDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task AddAsync_And_GetByChainAsync_Work()
        {
            using var db = CreateDb();
            var repo = new BlockchainRepository(db);

            var rec = new BlockchainRecord { Chain = "eth", RawData = "{}", CreatedAt = DateTime.UtcNow };
            await repo.AddAsync(rec);

            var result = await repo.GetByChainAsync("eth");
            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("eth", result.First().Chain);
        }
    }
}
