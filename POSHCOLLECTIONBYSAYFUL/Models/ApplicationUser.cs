using Microsoft.AspNetCore.Identity;

namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
    }
}