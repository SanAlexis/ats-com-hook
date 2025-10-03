using System.ComponentModel.DataAnnotations;

namespace ATS.ComHook.Core.Entities;

public class Webhook : BaseEntity
{
    [Required]
    [MaxLength(255)]
    [Url]
    public string Url { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(500)]
    public string? Description { get; set; }
    
    [Required]
    public string Events { get; set; } = string.Empty; // JSON array des événements écoutés
    
    [MaxLength(255)]
    public string? Secret { get; set; } // Pour signer les webhooks
    
    public bool IsActive { get; set; } = true;
    
    public int RetryCount { get; set; } = 3;
    public int TimeoutSeconds { get; set; } = 30;
    
    public DateTime? LastTriggeredAt { get; set; }
    public DateTime? LastSuccessAt { get; set; }
    public DateTime? LastFailureAt { get; set; }
    
    [MaxLength(1000)]
    public string? LastError { get; set; }
    
    // Headers HTTP personnalisés (JSON)
    public string? Headers { get; set; }
    
    // Navigation properties
    public ICollection<WebhookDelivery> Deliveries { get; set; } = new List<WebhookDelivery>();
}