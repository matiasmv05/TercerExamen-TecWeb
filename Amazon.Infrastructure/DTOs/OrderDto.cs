namespace Amazon.infrastructure.DTOs
{
    public class OrderDto
    {
        public int? Id { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }

        public List<OrderItemDto> OrderItems { get; set; } = new();
    }
}
