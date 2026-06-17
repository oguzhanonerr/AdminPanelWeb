using Microsoft.AspNetCore.Http; 
using System.ComponentModel.DataAnnotations;

namespace AdminPanel.Models.ViewModel
{
    public class ProductCreateViewModel
    {
        public string? ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public IFormFile? ProductImage { get; set; }
        public int CategoryId { get; set; }

    }
}