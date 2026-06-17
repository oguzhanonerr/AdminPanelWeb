namespace AdminPanel.Models.ViewModel
{
    public class ProductEditViewModel
    {
        public int ProductId { get; set; } 
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public int CategoryId { get; set; }
        public IFormFile? ProductImage { get; set; }
        public string? ExistingImagePath { get; set; }
    }
}
