using BankService.Service;
using Microsoft.AspNetCore.Mvc;

namespace BankService.Controllers
{
    [ApiController]
    [Route("api/")]
    public class GetBanksController : ControllerBase
    {
        private readonly IBankService _bankService;
        private readonly ILogger<GetBanksController> _logger;

        public GetBanksController(IBankService bankService, ILogger<GetBanksController> logger)
        {
            _bankService = bankService;
            _logger = logger;
        }

        [HttpGet("GetBanks")]
        public async Task<IActionResult> GetBanks()
        {
            try
            {
                var banks = await _bankService.GetBanksAsync();
                return Ok(banks);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "No banks returned");
                return NotFound(new { Message = ex.Message });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "External API call failed");
                return StatusCode(503, new { Message = "Bank service unavailable. Please try again later." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error");
                return StatusCode(500, new { Message = "An unexpected error occurred." });
            }
        }
    }
}