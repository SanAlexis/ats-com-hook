using ATS.ComHook.Core.Entities;
using ATS.ComHook.Core.Enums;
using ATS.ComHook.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATS.ComHook.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly ComHookDbContext _context;
    private readonly ILogger<NotificationsController> _logger;

    public NotificationsController(ComHookDbContext context, ILogger<NotificationsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Récupère toutes les notifications avec pagination
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Notification>>> GetNotifications(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] NotificationType? type = null,
        [FromQuery] NotificationStatus? status = null)
    {
        try
        {
            var query = _context.Notifications
                .Include(n => n.Template)
                .AsQueryable();

            if (type.HasValue)
                query = query.Where(n => n.Type == type.Value);

            if (status.HasValue)
                query = query.Where(n => n.Status == status.Value);

            var totalCount = await query.CountAsync();
            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            Response.Headers.Add("X-Total-Count", totalCount.ToString());
            Response.Headers.Add("X-Page", page.ToString());
            Response.Headers.Add("X-Page-Size", pageSize.ToString());

            return Ok(notifications);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des notifications");
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Récupère une notification par son ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Notification>> GetNotification(Guid id)
    {
        try
        {
            var notification = await _context.Notifications
                .Include(n => n.Template)
                .Include(n => n.Logs)
                .FirstOrDefaultAsync(n => n.Id == id);

            if (notification == null)
                return NotFound($"Notification avec l'ID {id} introuvable");

            return Ok(notification);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération de la notification {NotificationId}", id);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Crée une nouvelle notification
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Notification>> CreateNotification([FromBody] CreateNotificationRequest request)
    {
        try
        {
            var notification = new Notification
            {
                Type = request.Type,
                Subject = request.Subject,
                Content = request.Content,
                Recipient = request.Recipient,
                Sender = request.Sender,
                TemplateId = request.TemplateId,
                Priority = request.Priority,
                ScheduledAt = request.ScheduledAt,
                Metadata = request.Metadata
            };

            _context.Notifications.Add(notification);

            // Log de création
            var log = new NotificationLog
            {
                NotificationId = notification.Id,
                Action = "created",
                Details = "Notification créée via API",
                Source = "API"
            };
            _context.NotificationLogs.Add(log);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Notification créée avec l'ID {NotificationId}", notification.Id);

            return CreatedAtAction(nameof(GetNotification), new { id = notification.Id }, notification);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création de la notification");
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Met à jour le statut d'une notification
    /// </summary>
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateNotificationStatus(Guid id, [FromBody] UpdateStatusRequest request)
    {
        try
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return NotFound($"Notification avec l'ID {id} introuvable");

            var oldStatus = notification.Status;
            notification.Status = request.Status;
            notification.UpdatedAt = DateTime.UtcNow;

            if (request.Status == NotificationStatus.Sent)
                notification.SentAt = DateTime.UtcNow;
            else if (request.Status == NotificationStatus.Delivered)
                notification.DeliveredAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(request.ErrorMessage))
                notification.ErrorMessage = request.ErrorMessage;

            // Log du changement de statut
            var log = new NotificationLog
            {
                NotificationId = notification.Id,
                Action = "status_changed",
                Details = $"Statut changé de {oldStatus} à {request.Status}",
                Source = "API",
                Metadata = request.ErrorMessage
            };
            _context.NotificationLogs.Add(log);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Statut de la notification {NotificationId} mis à jour: {OldStatus} -> {NewStatus}", 
                id, oldStatus, request.Status);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du statut de la notification {NotificationId}", id);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Supprime une notification (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNotification(Guid id)
    {
        try
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return NotFound($"Notification avec l'ID {id} introuvable");

            notification.IsDeleted = true;
            notification.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Notification {NotificationId} supprimée", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la suppression de la notification {NotificationId}", id);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }
}

// DTOs pour les requêtes
public record CreateNotificationRequest(
    NotificationType Type,
    string Subject,
    string Content,
    string Recipient,
    string? Sender = null,
    Guid? TemplateId = null,
    Priority Priority = Priority.Normal,
    DateTime? ScheduledAt = null,
    string? Metadata = null
);

public record UpdateStatusRequest(
    NotificationStatus Status,
    string? ErrorMessage = null
);