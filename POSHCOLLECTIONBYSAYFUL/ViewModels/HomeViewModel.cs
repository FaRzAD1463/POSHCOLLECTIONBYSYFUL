using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> FeaturedProducts { get; set; } = new();
        public List<Product> NewArrivals { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}