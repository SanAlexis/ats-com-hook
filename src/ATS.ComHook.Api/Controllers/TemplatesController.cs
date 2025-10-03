using ATS.ComHook.Core.Entities;
using ATS.ComHook.Core.Enums;
using ATS.ComHook.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ATS.ComHook.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TemplatesController : ControllerBase
{
    private readonly ComHookDbContext _context;
    private readonly ILogger<TemplatesController> _logger;

    public TemplatesController(ComHookDbContext context, ILogger<TemplatesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Récupère tous les templates
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NotificationTemplate>>> GetTemplates(
        [FromQuery] NotificationType? type = null,
        [FromQuery] string? language = null,
        [FromQuery] bool? isActive = null)
    {
        try
        {
            var query = _context.NotificationTemplates.AsQueryable();

            if (type.HasValue)
                query = query.Where(t => t.Type == type.Value);

            if (!string.IsNullOrEmpty(language))
                query = query.Where(t => t.Language == language);

            if (isActive.HasValue)
                query = query.Where(t => t.IsActive == isActive.Value);

            var templates = await query
                .OrderBy(t => t.Name)
                .ToListAsync();

            return Ok(templates);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération des templates");
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Récupère un template par son ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<NotificationTemplate>> GetTemplate(Guid id)
    {
        try
        {
            var template = await _context.NotificationTemplates
                .FirstOrDefaultAsync(t => t.Id == id);

            if (template == null)
                return NotFound($"Template avec l'ID {id} introuvable");

            return Ok(template);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération du template {TemplateId}", id);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Récupère un template par son nom
    /// </summary>
    [HttpGet("by-name/{name}")]
    public async Task<ActionResult<NotificationTemplate>> GetTemplateByName(string name)
    {
        try
        {
            var template = await _context.NotificationTemplates
                .FirstOrDefaultAsync(t => t.Name == name && t.IsActive);

            if (template == null)
                return NotFound($"Template avec le nom '{name}' introuvable");

            return Ok(template);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la récupération du template {TemplateName}", name);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Crée un nouveau template
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<NotificationTemplate>> CreateTemplate([FromBody] CreateTemplateRequest request)
    {
        try
        {
            // Vérifier l'unicité du nom
            var existingTemplate = await _context.NotificationTemplates
                .FirstOrDefaultAsync(t => t.Name == request.Name);

            if (existingTemplate != null)
                return Conflict($"Un template avec le nom '{request.Name}' existe déjà");

            var template = new NotificationTemplate
            {
                Name = request.Name,
                Description = request.Description,
                Type = request.Type,
                Subject = request.Subject,
                HtmlContent = request.HtmlContent,
                TextContent = request.TextContent,
                Variables = request.Variables,
                Language = request.Language ?? "fr",
                IsActive = request.IsActive ?? true,
                Version = request.Version ?? "1.0"
            };

            _context.NotificationTemplates.Add(template);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Template créé avec l'ID {TemplateId}", template.Id);

            return CreatedAtAction(nameof(GetTemplate), new { id = template.Id }, template);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création du template");
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Met à jour un template
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTemplate(Guid id, [FromBody] UpdateTemplateRequest request)
    {
        try
        {
            var template = await _context.NotificationTemplates.FindAsync(id);
            if (template == null)
                return NotFound($"Template avec l'ID {id} introuvable");

            template.Description = request.Description ?? template.Description;
            template.Subject = request.Subject ?? template.Subject;
            template.HtmlContent = request.HtmlContent ?? template.HtmlContent;
            template.TextContent = request.TextContent ?? template.TextContent;
            template.Variables = request.Variables ?? template.Variables;
            template.Language = request.Language ?? template.Language;
            template.IsActive = request.IsActive ?? template.IsActive;
            template.Version = request.Version ?? template.Version;
            template.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Template {TemplateId} mis à jour", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du template {TemplateId}", id);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Active/désactive un template
    /// </summary>
    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> ToggleTemplate(Guid id)
    {
        try
        {
            var template = await _context.NotificationTemplates.FindAsync(id);
            if (template == null)
                return NotFound($"Template avec l'ID {id} introuvable");

            template.IsActive = !template.IsActive;
            template.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Template {TemplateId} {Action}", id, template.IsActive ? "activé" : "désactivé");

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la mise à jour du template {TemplateId}", id);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }

    /// <summary>
    /// Supprime un template (soft delete)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTemplate(Guid id)
    {
        try
        {
            var template = await _context.NotificationTemplates.FindAsync(id);
            if (template == null)
                return NotFound($"Template avec l'ID {id} introuvable");

            template.IsDeleted = true;
            template.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Template {TemplateId} supprimé", id);

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la suppression du template {TemplateId}", id);
            return StatusCode(500, "Une erreur interne s'est produite");
        }
    }
}

// DTOs pour les requêtes
public record CreateTemplateRequest(
    string Name,
    string? Description,
    NotificationType Type,
    string Subject,
    string HtmlContent,
    string? TextContent = null,
    string? Variables = null,
    string? Language = "fr",
    bool? IsActive = true,
    string? Version = "1.0"
);

public record UpdateTemplateRequest(
    string? Description = null,
    string? Subject = null,
    string? HtmlContent = null,
    string? TextContent = null,
    string? Variables = null,
    string? Language = null,
    bool? IsActive = null,
    string? Version = null
);