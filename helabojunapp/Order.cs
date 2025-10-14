using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelabojunSystem.Models
{
    public class Order
    {
        public int Id { get; set; }       // Order ID (auto increment)
        public DateTime Date { get; set; } // Order date/time
        public decimal Total { get; set; } // Total price
    }
}
