using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FitModule.IntegrationTests
{
    public class ApiEndpointsTests(WebApplicationFactory<Program> factory)
        : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client = factory.CreateClient();
        private readonly Guid _seededUserId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        private readonly Guid _seededClassId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        [Fact]
        public async Task GetMemberProfile_ReturnsOk_ForSeededUser()
        {
            var response = await _client.GetAsync($"/members/{_seededUserId}");

            response.EnsureSuccessStatusCode();
            var profile = await response.Content.ReadFromJsonAsync<MemberProfileDto>();

            Assert.NotNull(profile);
            Assert.Equal("John", profile.FirstName);
            Assert.Equal("Doe", profile.LastName);
        }

        [Fact]
        public async Task GetMemberProfile_ReturnsNotFound_ForUnknownUser()
        {
            var randomId = Guid.NewGuid();
            var response = await _client.GetAsync($"/members/{randomId}");

            Assert.Equal(System.Net.HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task ReserveSchedulingSpot_ReturnsOk_ForValidReservation()
        {
            var req = new { UserId = _seededUserId, ClassId = _seededClassId };
            var response = await _client.PostAsJsonAsync("/scheduling/reserve", req);

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Spot reserved", content);
        }

        [Fact]
        public async Task ProcessPayment_ReturnsOk()
        {
            var req = new { UserId = _seededUserId, Amount = 50.00m };
            var response = await _client.PostAsJsonAsync("/billing/pay", req);

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains("Payment processed", content);
        }

        [Fact]
        public async Task GetBalance_ReturnsOk_WithBalance()
        {
            var response = await _client.GetAsync($"/billing/balance/{_seededUserId}");

            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            Assert.Contains(_seededUserId.ToString(), content, StringComparison.OrdinalIgnoreCase);
        }

        // Just capturing the DTO shape expected
        public class MemberProfileDto
        {
            public Guid UserId { get; set; }
            public required string FirstName { get; set; }
            public required string LastName { get; set; }
        }
    }
}
