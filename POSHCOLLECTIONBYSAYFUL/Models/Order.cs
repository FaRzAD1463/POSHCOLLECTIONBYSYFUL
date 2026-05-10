using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal Total { get; set; }
        public string Status { get; set; } = "Pending";
        public string ShippingAddress { get; set; } = string.Empty;
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public string? CustomerEmail { get; set; }
        public string? CustomerName { get; set; }
    }
}