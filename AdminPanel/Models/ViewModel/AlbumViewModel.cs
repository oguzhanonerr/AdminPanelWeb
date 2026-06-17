using Microsoft.AspNetCore.Http; 
using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Models.ViewModel
{
    public class AlbumViewModel
    {
        public string? GalleryName { get; set; }
        public IFormFile? GalleryImage { get; set; }
        public int AlbumId { get; set; }
    }
}
