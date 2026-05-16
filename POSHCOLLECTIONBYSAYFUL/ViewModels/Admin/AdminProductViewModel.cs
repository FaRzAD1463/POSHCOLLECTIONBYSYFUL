using POSHCOLLECTIONBYSYFUL.Models;
using System.ComponentModel.DataAnnotations;

namespace POSHCOLLECTIONBYSYFUL.ViewModels.Admin
{
    public class AdminProductViewModel
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Range(1, 999999)]
        public decimal Price { get; set; }

        [Required]
        [MaxLength(100)]
        public string Color { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Sizes { get; set; } = string.Empty;

        [Required]
        [Range(0, 9999)]
        public int Stock { get; set; }

        [Required]
        public int CategoryId { get; set; }

        public bool IsNew { get; set; }
        public bool IsFeatured { get; set; }

        [MaxLength(500)] public string? ExistingImageUrl { get; set; }
        [MaxLength(500)] public string? ExistingImage2Url { get; set; }
        [MaxLength(500)] public string? ExistingImage3Url { get; set; }
        [MaxLength(500)] public string? ExistingImage4Url { get; set; }

        public IFormFile? ImageFile { get; set; }
        public IFormFile? ImageFile2 { get; set; }
        public IFormFile? ImageFile3 { get; set; }
        public IFormFile? ImageFile4 { get; set; }

        public List<Category> Categories { get; set; } = new();

        [MaxLength(100)]
        public string? SubCategory { get; set; }
    }
}