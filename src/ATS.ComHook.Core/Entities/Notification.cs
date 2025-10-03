using ATS.ComHook.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ATS.ComHook.Core.Entities;

public class Notification : BaseEntity
{
    [Required]
    public NotificationType Type { get; set; }
    
    [Required]
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    
    [Required]
    public Priority Priority { get; set; } = Priority.Normal;
    
    [Required]
    [MaxLength(500)]
    public string Subject { get; set; } = string.Empty;
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(255)]
    [EmailAddress]
    public string Recipient { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string? Sender { get; set; }
    
    public Guid? TemplateId { get; set; }
    public NotificationTemplate? Template { get; set; }
    
    public string? Metadata { get; set; } // JSON pour données additionnelles
    
    public DateTime? ScheduledAt { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    
    public int RetryCount { get; set; } = 0;
    public int MaxRetries { get; set; } = 3;
    
    public string? ErrorMessage { get; set; }
    public string? ExternalId { get; set; } // ID du provider externe (SendGrid, Twilio, etc.)
    
    // Navigation properties
    public ICollection<NotificationLog> Logs { get; set; } = new List<NotificationLog>();
}