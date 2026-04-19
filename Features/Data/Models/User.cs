using System.ComponentModel.DataAnnotations;
using DocumentManagementSystem.Features.Data.Enums;

namespace DocumentManagementSystem.Features.Data.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public UserRole Role { get; set; } = UserRole.Staff;

    public ICollection<Document> AssignedDocuments { get; set; } = new List<Document>();
}
