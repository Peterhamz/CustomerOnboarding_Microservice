using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomerServices.Models.DTOs
{
    public class CustomerRequestDto
    {
        [Required] public string PhoneNumber { get; set; } = null!;
        [Required][EmailAddress] public string Email { get; set; } = null!;
        [Required][MinLength(8)] public string Password { get; set; } = null!;
        [Required] public int StateId { get; set; }
        [Required] public int LgaId { get; set; }

    }
}
