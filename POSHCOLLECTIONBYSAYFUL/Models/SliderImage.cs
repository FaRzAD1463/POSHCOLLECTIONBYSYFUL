namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class SliderImage
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty; // men or women
        public string? Label { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public int Order { get; set; } = 0;

    
    }
}