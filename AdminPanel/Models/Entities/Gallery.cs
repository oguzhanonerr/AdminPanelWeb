namespace AdminPanel.Models.Entities
{
    public class Gallery
    {
        public int GalleryId { get; set; }
        public string GalleryName { get; set; }
        public string GalleryImage { get; set; }
        public int AlbumId { get; set; }
        public Album? Album { get; set; }
    }
}
