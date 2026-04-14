using System;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Application.DTOs;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Persistence;
using Xunit;

namespace IntegrationTests
{
    public class BlockchainIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        public BlockchainIntegrationTests(WebApplicationFactory<Program> factory) => _factory = factory;

        [Fact]
        public async Task GetHistory_ReturnsSeededRecord()
        {
            var factory = _factory.WithWebHostBuilder(builder =>
            {
                builder.ConfigureServices(services =>
                {
                    // build a provider to get the scoped dbcontext
                    var sp = services.BuildServiceProvider();
                    using var scope = sp.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    db.BlockchainRecords.Add(new BlockchainRecord { Chain = "btc", RawData = "{\"sample\":true}", CreatedAt = DateTime.UtcNow });
                    db.SaveChanges();
                });
            });

            var client = factory.CreateClient();
            var resp = await client.GetAsync("/api/blockchain/btc");
            resp.EnsureSuccessStatusCode();

            var arr = await resp.Content.ReadFromJsonAsync<BlockchainDto[]>();
            Assert.NotNull(arr);
            Assert.True(arr.Length >= 1);
            Assert.Equal("btc", arr.First().Chain);
        }
    }
}
