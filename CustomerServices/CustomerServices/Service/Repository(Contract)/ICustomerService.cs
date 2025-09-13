using CustomerServices.Models.DTOs;

namespace CustomerServices.Service.Repository_Contract_
{
    public interface ICustomerService
    {
        Task<bool> VerifyOtpAsync(VerifyOtpRequestDto dto);
        Task<CustomerResponseDto> OnboardCustomerAsync(CustomerRequestDto dto);
        Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync();
        Task<bool> ResendOtpAsync(ResendOtpRequestDto dto);

    }


}
