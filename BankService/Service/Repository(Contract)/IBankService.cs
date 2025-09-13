using BankService.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankService.Service
{
    public interface IBankService
    {
        Task<IEnumerable<BankDto>> GetBanksAsync();
    }
}
