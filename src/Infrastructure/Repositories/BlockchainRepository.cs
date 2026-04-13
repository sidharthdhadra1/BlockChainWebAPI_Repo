using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class BlockchainRepository
    {
        private readonly AppDbContext _db;
        public BlockchainRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<BlockchainRecord>> GetByChainAsync(string chain)
        {
            return await _db.BlockchainRecords.Where(r => r.Chain == chain).OrderByDescending(r => r.CreatedAt).ToListAsync();
        }

        public async Task AddAsync(BlockchainRecord record)
        {
            await _db.BlockchainRecords.AddAsync(record);
            await _db.SaveChangesAsync();
        }
    }
}
