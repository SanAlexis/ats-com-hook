using ATS.ComHook.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ATS.ComHook.Core.Entities;

public class NotificationTemplate : BaseEntity
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Required]
    public NotificationType Type { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Subject { get; set; } = string.Empty;
    
    [Required]
    public string HtmlContent { get; set; } = string.Empty;
    
    public string? TextContent { get; set; }
    
    public string? Variables { get; set; } // JSON avec les variables disponibles
    
    [MaxLength(10)]
    public string Language { get; set; } = "fr";
    
    public bool IsActive { get; set; } = true;
    
    [MaxLength(50)]
    public string Version { get; set; } = "1.0";
    
    // Navigation properties
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}