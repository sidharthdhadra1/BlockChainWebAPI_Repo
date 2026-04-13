using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Application.Interfaces;
using Application.DTOs;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlockchainController : ControllerBase
    {
        private readonly IBlockchainService _service;
        public BlockchainController(IBlockchainService service) => _service = service;

        [HttpGet("{chain}")]
        public async Task<ActionResult<IEnumerable<BlockchainDto>>> Get(string chain)
        {
            var history = await _service.GetHistoryAsync(chain);
            return Ok(history);
        }

        [HttpPost("{chain}/fetch")]
        public async Task<ActionResult<BlockchainDto>> Fetch(string chain)
        {
            var dto = await _service.FetchAndStoreAsync(chain);
            return Ok(dto);
        }
    }
}
