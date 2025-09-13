using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankService.DTOs
{
    public class BankApiResponse
    {
        public List<BankDto> Result { get; set; } = new();
    }
}
