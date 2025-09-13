using BankService.Config;
using BankService.DTOs;
using System.Text.Json;

namespace BankService.Service
{
    public class BankServices : IBankService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BankServices> _logger;

        public BankServices(HttpClient httpClient, ILogger<BankServices> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<IEnumerable<BankDto>> GetBanksAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("alat-test/api/Shared/GetAllBanks");

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Failed to fetch banks. Status code: {StatusCode}", response.StatusCode);
                    throw new HttpRequestException($"External API call failed with status {response.StatusCode}");
                }

                var content = await response.Content.ReadAsStringAsync();
                var apiResult = JsonSerializer.Deserialize<GetBanksApiResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (apiResult == null)
                    throw new InvalidOperationException("API returned null response.");

                if (apiResult.HasError)
                    throw new InvalidOperationException($"API error: {apiResult.ErrorMessage}");

                if (apiResult.Result == null || !apiResult.Result.Any())
                    throw new InvalidOperationException("No bank data returned from API.");

                return apiResult.Result.Select(b => new BankDto
                {
                    BankName = b.BankName,
                    BankCode = b.BankCode
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching banks from Wema API");
                throw;
            }
        }
    }

}
