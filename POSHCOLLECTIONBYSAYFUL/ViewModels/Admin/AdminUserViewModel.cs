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
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty; // FIXED (capital L)

        [Required]
        public string Designation { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        public bool IsAdmin { get; set; } = true;
    }
}