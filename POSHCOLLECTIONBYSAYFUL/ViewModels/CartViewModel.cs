using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.ViewModels
{
    public class CartViewModel
    {
        public List<CartItem> Items { get; set; } = new();
        public decimal Subtotal => Items.Sum(i => i.Product.Price * i.Quantity);
        public decimal Shipping => Subtotal >= 5000 ? 0 : 150;
        public decimal Total => Subtotal + Shipping;
    }
}