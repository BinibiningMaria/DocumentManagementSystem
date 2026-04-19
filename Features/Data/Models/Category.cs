using System.ComponentModel.DataAnnotations;

namespace DocumentManagementSystem.Features.Data.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
