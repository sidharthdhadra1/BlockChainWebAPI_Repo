using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Interfaces;
using Infrastructure.Repositories;
using Infrastructure.Clients;
using Domain.Entities;


namespace Application.Services
{
    public class BlockchainService : IBlockchainService
    {
        private readonly BlockchainRepository _repo;
        private readonly BlockCypherClient _client;
        public BlockchainService(BlockchainRepository repo, BlockCypherClient client) => (_repo, _client) = (repo, client);

        public async Task<IEnumerable<BlockchainDto>> GetHistoryAsync(string chain)
        {
            var records = await _repo.GetByChainAsync(chain);
            return records.Select(r => new BlockchainDto { Chain = r.Chain, RawData = r.RawData, CreatedAt = r.CreatedAt });
        }

        public async Task<BlockchainDto> FetchAndStoreAsync(string chain)
        {
            // Compose url for chain resource
            var url = $"v1/{chain}/main"; // e.g. btc/main, eth/main
            var json = await _client.GetChainAsync(url);

            var dto = new BlockchainDto { Chain = chain, RawData = json, CreatedAt = System.DateTime.UtcNow };

            var entity = new BlockchainRecord { Chain = dto.Chain, RawData = dto.RawData, CreatedAt = dto.CreatedAt };
            await _repo.AddAsync(entity);

            return dto;
        }
    }
}
