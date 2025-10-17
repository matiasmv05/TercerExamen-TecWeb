using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amazon.Core.Entities
{
    public partial class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Cart"; // Cart, Paid, Cancelled
        public DateTime? UpdatedAt { get; set; }
        public User User { get; set; }
        public ICollection<Order_Item> OrderItems { get; set; } = new List<Order_Item>();
        public Payment? Payment { get; set; } = null;
    }
}
