using System.ComponentModel.DataAnnotations;

namespace ETicaretKatalog.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Marka adı zorunludur.")]
        public string Name { get; set; } = string.Empty;

        public List<Product>? Products { get; set; }
    }
}