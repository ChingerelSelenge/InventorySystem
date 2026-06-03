using System.ComponentModel.DataAnnotations; 
using System.ComponentModel.DataAnnotations.Schema; 
namespace InventorySystem.Models { 
    public class Product { 
        public int Id { get; set; } [Required(ErrorMessage = "Бараа нэр заавал байна")] [StringLength(200, MinimumLength = 2, ErrorMessage = "2-200 тэмдэгт байна")] 
        public string Name { get; set; } = string.Empty; [Required(ErrorMessage = "Үнэ заавал байна")] [Range(0, 999999999, ErrorMessage = "Үнэ 0-ээс дээш байна")] [Column(TypeName = "decimal(18,2)")] 
        public decimal Price { get; set; } [Range(0, int.MaxValue, ErrorMessage = "Нөөц 0-ээс дээш байна")] 
        public int StockQuantity { get; set; } 
        public int CategoryId { get; set; } 
        public Category? Category { get; set; } 
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
        public bool IsActive { get; set; } = true; } }