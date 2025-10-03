using System.ComponentModel.DataAnnotations;

namespace ATS.ComHook.Core.Entities;

public class NotificationLog : BaseEntity
{
    [Required]
    public Guid NotificationId { get; set; }
    public Notification Notification { get; set; } = null!;
    
    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty; // "created", "sent", "delivered", "failed", etc.
    
    [MaxLength(1000)]
    public string? Details { get; set; }
    
    public string? Metadata { get; set; } // JSON pour données additionnelles
    
    [MaxLength(100)]
    public string? Source { get; set; } // Source du log (API, Worker, Webhook, etc.)
}