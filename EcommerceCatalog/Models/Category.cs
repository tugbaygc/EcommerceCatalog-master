using System.ComponentModel.DataAnnotations;

namespace ETicaretKatalog.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Kategori adı 50 karakterden uzun olamaz.")]
        public string Name { get; set; } = string.Empty;

        public List<Product>? Products { get; set; }
    }
}