namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class CartItem
    {
        public int Id { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string SelectedSize { get; set; } = string.Empty;
        public Product Product { get; set; } = null!;
    }
}