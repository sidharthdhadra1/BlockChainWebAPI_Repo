using System.Net.Http.Json;
using System.Threading.Tasks;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace FunctionalTests
{
    public class BlockchainFunctionalTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        public BlockchainFunctionalTests(WebApplicationFactory<Program> factory) => _factory = factory;

        [Fact]
        public async Task FetchEndpoint_StoresAndReturnsData()
        {
            var client = _factory.CreateClient();

            var post = await client.PostAsync("/api/blockchain/btc/fetch", null);
            post.EnsureSuccessStatusCode();

            var get = await client.GetAsync("/api/blockchain/btc");
            get.EnsureSuccessStatusCode();

            var items = await get.Content.ReadFromJsonAsync<BlockchainDto[]>();
            Assert.NotNull(items);
            Assert.True(items.Length >= 1);
        }
    }
}
