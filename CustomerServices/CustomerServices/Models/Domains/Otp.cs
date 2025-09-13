using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Data.Entities
{
    public class Otp
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public Customers Customer { get; set; } = null!;
        public string CodeHash { get; set; } = null!; // store hashed
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
        public int Attempts { get; set; } = 0;
        public DateTime CreatedAt { get; set; }
    }
}
