using System.ComponentModel.DataAnnotations;

namespace DocumentManagementSystem.Features.Data.Models;

public class Document
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
    public int CategoryId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? AssignedUserId { get; set; }

    public Category? Category { get; set; }

    public User? AssignedUser { get; set; }
}
