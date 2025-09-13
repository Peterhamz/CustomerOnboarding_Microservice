using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerServices.Models.DTOs
{
    public class VerifyOtpRequestDto
    {
        [Required] public string PhoneNumber { get; set; } = null!;
        [Required] public string Code { get; set; } = null!;
    }
}
