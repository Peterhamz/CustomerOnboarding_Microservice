using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Data.Entities
{
    public class Customers
    {
        public Guid Id { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public int StateId { get; set; }
        public int LgaId { get; set; }
        public bool IsPhoneVerified { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        // navigation
        public State? State { get; set; }
        public Lga? Lga { get; set; }
    }
}
