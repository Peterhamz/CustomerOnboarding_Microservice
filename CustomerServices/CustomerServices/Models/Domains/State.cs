using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Customer.Data.Entities
{

    public class State
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public ICollection<Lga> Lgas { get; set; } = new List<Lga>();
    }
}
