namespace AdminPanel.Models.Entities
{
    public class Album
    {
        public int AlbumId { get; set; }
        public string AlbumTitle { get; set; }
        public string AlbumImage { get; set; }
        public ICollection<Gallery> Galleries { get; set; }
    }
}
