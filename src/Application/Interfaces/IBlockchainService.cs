using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces
{
    public interface IBlockchainService
    {
        Task<IEnumerable<BlockchainDto>> GetHistoryAsync(string chain);
        Task<BlockchainDto> FetchAndStoreAsync(string chain);
    }
}
