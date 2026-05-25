namespace POSHCOLLECTIONBYSYFUL.Models
{
    public class BoutiqueMedia
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;

        public int Order { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public DateTime UploadedAt { get; set; } = DateTime.Now;


    }
}
