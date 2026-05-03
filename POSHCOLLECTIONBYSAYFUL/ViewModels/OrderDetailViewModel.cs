using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.ViewModels
{
    public class OrderDetailViewModel
    {
        public Order Order { get; set; } = null!;
        public List<OrderItem> Items { get; set; } = new();
    }
}