using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminPanel.Models.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string? ProductImage { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
