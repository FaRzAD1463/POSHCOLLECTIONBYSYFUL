using System.ComponentModel.DataAnnotations;

namespace POSHCOLLECTIONBYSYFUL.ViewModels.Admin
{
    public class AdminUserViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
    }

    public class AdminUserListViewModel
    {
        public List<AdminUserViewModel> Users { get; set; } = new();
        public CreateAdminUserViewModel CreateForm { get; set; } = new();
    }

    public class CreateAdminUserViewModel
    {
        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        // Admin accounts use a stronger minimum than regular customers (10 vs 6).
        [Required]
        [MinLength(10)]
        [MaxLength(128)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Designation { get; set; } = string.Empty;

        [Required]
        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsAdmin { get; set; } = true;
    }
}