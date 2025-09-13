using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Moq.Protected;
using BankService.Service;

namespace BankService.Test
{
    public class BankServiceTests
    {
        private HttpClient CreateHttpClient(HttpStatusCode code, string content)
        {
            var handlerMock = new Mock<HttpMessageHandler>(MockBehavior.Strict);
            handlerMock
               .Protected()
               .Setup<Task<HttpResponseMessage>>(
                   "SendAsync",
                   ItExpr.IsAny<HttpRequestMessage>(),
                   ItExpr.IsAny<CancellationToken>()
               )
               .ReturnsAsync(new HttpResponseMessage
               {
                   StatusCode = code,
                   Content = new StringContent(content)
               })
               .Verifiable();

            return new HttpClient(handlerMock.Object)
            {
                BaseAddress = new System.Uri("https://wema-alatdev-apimgt.azure-api.net/")
            };
        }

        [Fact]
        public async Task GetBanksAsync_ReturnsBanks_OnSuccess()
        {
            var apiResp = new
            {
                result = new[] { new { bankName = "Wema Bank", bankCode = "035" } },
                errorMessage = (string)null,
                errorMessages = new string[] { },
                hasError = false,
                timeGenerated = System.DateTime.UtcNow
            };
            var content = JsonSerializer.Serialize(apiResp);

            var client = CreateHttpClient(HttpStatusCode.OK, content);
            var logger = new Mock<ILogger<BankServices>>().Object;
            var service = new BankServices(client, logger);

            var banks = await service.GetBanksAsync();

            Assert.Single(banks);
            Assert.Equal("Wema Bank", banks.First().BankName);
        }

        [Fact]
        public async Task GetBanksAsync_Throws_OnNonSuccessStatus()
        {
            var client = CreateHttpClient(HttpStatusCode.InternalServerError, "");
            var logger = new Mock<ILogger<BankServices>>().Object;
            var service = new BankServices(client, logger);

            await Assert.ThrowsAsync<HttpRequestException>(() => service.GetBanksAsync());
        }
    }
}
