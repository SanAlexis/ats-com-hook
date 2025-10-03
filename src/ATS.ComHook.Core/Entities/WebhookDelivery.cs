using System.ComponentModel.DataAnnotations;

namespace ATS.ComHook.Core.Entities;

public class WebhookDelivery : BaseEntity
{
    [Required]
    public Guid WebhookId { get; set; }
    public Webhook Webhook { get; set; } = null!;
    
    [Required]
    [MaxLength(100)]
    public string EventType { get; set; } = string.Empty;
    
    [Required]
    public string Payload { get; set; } = string.Empty;
    
    public int HttpStatusCode { get; set; }
    
    [MaxLength(1000)]
    public string? ResponseBody { get; set; }
    
    [MaxLength(1000)]
    public string? ErrorMessage { get; set; }
    
    public int AttemptNumber { get; set; } = 1;
    public bool IsSuccessful { get; set; } = false;
    
    public DateTime AttemptedAt { get; set; } = DateTime.UtcNow;
    public DateTime? NextRetryAt { get; set; }
    
    public long DurationMs { get; set; } // Durée de la requête en millisecondes
}