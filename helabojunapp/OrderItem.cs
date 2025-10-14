using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelabojunSystem.Models
{
    public class OrderItem
    {
        public int Id { get; set; }           // id
        public int OrderId { get; set; }      // order_id FK
        public int FoodId { get; set; }       // food_id FK
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal LineTotal { get; set; }
        public string FoodName { get; set; }  // optional for temp display
    }
}
