using System.ComponentModel.DataAnnotations;

namespace InventorySystem.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ангилал нэр заавал байна")]
    [StringLength(100, ErrorMessage = "100 тэмдэгтээс хэтрэхгүй байна")]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}