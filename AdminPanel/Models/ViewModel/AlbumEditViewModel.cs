namespace AdminPanel.Models.ViewModel
{
    public class AlbumEditViewModel
    {
        public int GalleryId { get; set; }
        public string GalleryName { get; set; }
        public int AlbumId { get; set; }
        public IFormFile? GalleryImage { get; set; }
        public string? ExistingGalleryImagePath { get; set; }
    }
}
