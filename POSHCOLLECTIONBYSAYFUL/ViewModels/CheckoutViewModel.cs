using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace POSHCOLLECTIONBYSYFUL.ViewModels
{
    public class CheckoutViewModel
    {
        // ── Customer details ──
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string PostalCode { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Notes { get; set; } = string.Empty;

        // ── Delivery option — validated against allowed values ──
        [Required]
        [RegularExpression("^(standard|express|pickup)$",
            ErrorMessage = "Invalid delivery option.")]
        public string DeliveryOption { get; set; } = "standard";

        // ── Discount ──
        [MaxLength(50)]
        public string? DiscountCode { get; set; }

        // ── Financial fields — NEVER bound from client POST ──
        // [BindNever] means these cannot be sent by the browser and overridden.
        // The controller always recalculates these server-side from actual cart items.
        [BindNever] public decimal Subtotal { get; set; }
        [BindNever] public decimal Shipping { get; set; }
        [BindNever] public decimal Total { get; set; }
        [BindNever] public decimal DiscountAmount { get; set; }
    }
}