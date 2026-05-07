using System.ComponentModel.DataAnnotations;

namespace POSHCOLLECTIONBYSYFUL.ViewModels
{
    public class CheckoutViewModel
    {
        [Required] public string FirstName { get; set; } = string.Empty;
        [Required] public string LastName { get; set; } = string.Empty;
        [Required][EmailAddress] public string Email { get; set; } = string.Empty;
        [Required] public string Phone { get; set; } = string.Empty;
        [Required] public string Address { get; set; } = string.Empty;
        [Required] public string City { get; set; } = string.Empty;
        [Required] public string PostalCode { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        [Required]
        public string DeliveryOption { get; set; } = "standard";
        public decimal Subtotal { get; set; }
        public decimal Shipping { get; set; }
        public decimal Total { get; set; }

        public string? DiscountCode { get; set; }

        public decimal DiscountAmount { get; set; }
    }
}