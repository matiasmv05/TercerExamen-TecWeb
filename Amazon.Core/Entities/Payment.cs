using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amazon.Core.Entities
{
    public partial class Payment
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Completed, Failed
        public decimal TotalAmount { get; set; } = 0m;
        public DateTime CreatedAt { get; set; }
        public Order? Order { get; set; } 
    }
}
