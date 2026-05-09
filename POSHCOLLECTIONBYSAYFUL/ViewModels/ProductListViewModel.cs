using POSHCOLLECTIONBYSYFUL.Models;

namespace POSHCOLLECTIONBYSYFUL.ViewModels
{
    public class ProductListViewModel
    {
        public List<Product> Products { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public string? CurrentCategory { get; set; }
        public string? CurrentSubCategory { get; set; }
        public string SortBy { get; set; } = "newest";
        public int TotalCount { get; set; }
    }
}