namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string SelectedSize { get; set; } = string.Empty;
        public Product Product { get; set; } = null!;
        public Order Order { get; set; } = null!;
    }
}