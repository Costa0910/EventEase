using System.ComponentModel.DataAnnotations;
namespace EventEase.Models;

public class EventModel
{
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(500), Required]
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    [Required, MaxLength(200)]
    public string Location { get; set; } = string.Empty;
    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsFeatured { get; set; }
}