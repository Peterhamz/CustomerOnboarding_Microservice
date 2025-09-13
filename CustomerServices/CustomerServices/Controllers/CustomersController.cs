using CustomerServices.Models.DTOs;
using CustomerServices.Service.Repository;
using CustomerServices.Service.Repository_Contract_;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {

        private readonly ICustomerService _svc;
        private readonly IWebHostEnvironment _env;
        public CustomersController(ICustomerService svc, IWebHostEnvironment env)
        { 
            _svc = svc;
            _env = env;
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] CustomerRequestDto dto)
        {
            try
            {
                await _svc.OnboardCustomerAsync(dto);
                return Accepted(new { message = "OTP sent to phone (check logs for mock SMS)" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost("verify")]
        public async Task<IActionResult> Verify([FromBody] VerifyOtpRequestDto dto)
        {
            try
            {
                await _svc.VerifyOtpAsync(dto);
                return Ok(new { message = "Phone verified. Welcome on board" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var all = await _svc.GetAllCustomersAsync();
            return Ok(all);
        }

        [HttpPost("resend-otp")]
        public async Task<IActionResult> ResendOtp([FromBody] ResendOtpRequestDto dto)
        {
            var success = await _svc.ResendOtpAsync(dto);
            if (!success) return BadRequest("Unable to resend OTP.");

            return Ok(new { Message = "OTP resent successfully." });
        }
    }
}
