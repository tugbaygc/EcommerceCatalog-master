using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ETicaretKatalog.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı boş bırakılamaz.")]
        public string Name { get; set; } = string.Empty;

        [Range(0, 100000, ErrorMessage = "Fiyat 0 ile 100.000 arasında olmalıdır.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string? Description { get; set; }

        // --- YENİ EKLENEN E-TİCARET ÖZELLİKLERİ ---

        [Range(0, 10000, ErrorMessage = "Stok adedi eksi olamaz.")]
        public int StockQuantity { get; set; } // Stok Miktarı

        public string? ImageUrl { get; set; } // Ürün Görsel Linki (Opsiyonel)

        public bool IsActive { get; set; } = true; // Ürün satışta mı? (Varsayılan: Evet)

        // ------------------------------------------

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int BrandId { get; set; }
        public Brand? Brand { get; set; }
    }
}