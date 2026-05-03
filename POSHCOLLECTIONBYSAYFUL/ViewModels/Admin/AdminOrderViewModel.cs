using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.ViewModels.Admin
{
    public class AdminOrderViewModel
    {
        public List<Order> Orders { get; set; } = new();
        public string? FilterStatus { get; set; }
    }
}