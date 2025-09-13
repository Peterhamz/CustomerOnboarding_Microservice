using BankService.DTOs;
using RestEase;

namespace BankService.Config

{
    public interface IAlatApi
    {
        [Get("/alat-test/api/Shared/GetAllBanks")]
        Task<BankApiResponse> GetBanksAsync();
    }
}
