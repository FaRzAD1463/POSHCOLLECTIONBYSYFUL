namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class DiscountCode
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Type { get; set; } = "percentage"; // percentage or fixed
        public decimal Value { get; set; } // 10 = 10% or ৳10
        public decimal MinOrder { get; set; } = 0;
        public int UsageLimit { get; set; } = 0; // 0 = unlimited
        public int UsedCount { get; set; } = 0;
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}