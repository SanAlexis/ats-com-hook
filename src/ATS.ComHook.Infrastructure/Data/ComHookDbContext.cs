using ATS.ComHook.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace ATS.ComHook.Infrastructure.Data;

public class ComHookDbContext : DbContext
{
    public ComHookDbContext(DbContextOptions<ComHookDbContext> options) : base(options)
    {
    }

    public DbSet<Notification> Notifications { get; set; }
    public DbSet<NotificationTemplate> NotificationTemplates { get; set; }
    public DbSet<NotificationLog> NotificationLogs { get; set; }
    public DbSet<Webhook> Webhooks { get; set; }
    public DbSet<WebhookDelivery> WebhookDeliveries { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuration des entités
        ConfigureNotification(modelBuilder);
        ConfigureNotificationTemplate(modelBuilder);
        ConfigureNotificationLog(modelBuilder);
        ConfigureWebhook(modelBuilder);
        ConfigureWebhookDelivery(modelBuilder);

        // Filtres globaux pour soft delete
        modelBuilder.Entity<Notification>().HasQueryFilter(n => !n.IsDeleted);
        modelBuilder.Entity<NotificationTemplate>().HasQueryFilter(nt => !nt.IsDeleted);
        modelBuilder.Entity<NotificationLog>().HasQueryFilter(nl => !nl.IsDeleted);
        modelBuilder.Entity<Webhook>().HasQueryFilter(w => !w.IsDeleted);
        modelBuilder.Entity<WebhookDelivery>().HasQueryFilter(wd => !wd.IsDeleted);

        // Seed data
        SeedData(modelBuilder);
    }

    private static void ConfigureNotification(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Notification>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Subject).HasMaxLength(500);
            entity.Property(n => n.Recipient).HasMaxLength(255);
            entity.Property(n => n.Sender).HasMaxLength(255);
            entity.Property(n => n.CreatedBy).HasMaxLength(100);
            entity.Property(n => n.UpdatedBy).HasMaxLength(100);
            
            entity.HasIndex(n => n.Status);
            entity.HasIndex(n => n.Type);
            entity.HasIndex(n => n.Recipient);
            entity.HasIndex(n => n.CreatedAt);
            entity.HasIndex(n => n.ScheduledAt);

            entity.HasOne(n => n.Template)
                  .WithMany(t => t.Notifications)
                  .HasForeignKey(n => n.TemplateId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(n => n.Logs)
                  .WithOne(l => l.Notification)
                  .HasForeignKey(l => l.NotificationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureNotificationTemplate(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationTemplate>(entity =>
        {
            entity.HasKey(nt => nt.Id);
            entity.Property(nt => nt.Name).HasMaxLength(100);
            entity.Property(nt => nt.Description).HasMaxLength(500);
            entity.Property(nt => nt.Subject).HasMaxLength(200);
            entity.Property(nt => nt.Language).HasMaxLength(10);
            entity.Property(nt => nt.Version).HasMaxLength(50);
            entity.Property(nt => nt.CreatedBy).HasMaxLength(100);
            entity.Property(nt => nt.UpdatedBy).HasMaxLength(100);

            entity.HasIndex(nt => nt.Name);
            entity.HasIndex(nt => nt.Type);
            entity.HasIndex(nt => nt.Language);
            entity.HasIndex(nt => nt.IsActive);
        });
    }

    private static void ConfigureNotificationLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationLog>(entity =>
        {
            entity.HasKey(nl => nl.Id);
            entity.Property(nl => nl.Action).HasMaxLength(50);
            entity.Property(nl => nl.Details).HasMaxLength(1000);
            entity.Property(nl => nl.Source).HasMaxLength(100);
            entity.Property(nl => nl.CreatedBy).HasMaxLength(100);
            entity.Property(nl => nl.UpdatedBy).HasMaxLength(100);

            entity.HasIndex(nl => nl.NotificationId);
            entity.HasIndex(nl => nl.Action);
            entity.HasIndex(nl => nl.CreatedAt);
        });
    }

    private static void ConfigureWebhook(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Webhook>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Url).HasMaxLength(255);
            entity.Property(w => w.Name).HasMaxLength(100);
            entity.Property(w => w.Description).HasMaxLength(500);
            entity.Property(w => w.Secret).HasMaxLength(255);
            entity.Property(w => w.LastError).HasMaxLength(1000);
            entity.Property(w => w.CreatedBy).HasMaxLength(100);
            entity.Property(w => w.UpdatedBy).HasMaxLength(100);

            entity.HasIndex(w => w.Name);
            entity.HasIndex(w => w.IsActive);
            entity.HasIndex(w => w.LastTriggeredAt);

            entity.HasMany(w => w.Deliveries)
                  .WithOne(wd => wd.Webhook)
                  .HasForeignKey(wd => wd.WebhookId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureWebhookDelivery(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WebhookDelivery>(entity =>
        {
            entity.HasKey(wd => wd.Id);
            entity.Property(wd => wd.EventType).HasMaxLength(100);
            entity.Property(wd => wd.ResponseBody).HasMaxLength(1000);
            entity.Property(wd => wd.ErrorMessage).HasMaxLength(1000);
            entity.Property(wd => wd.CreatedBy).HasMaxLength(100);
            entity.Property(wd => wd.UpdatedBy).HasMaxLength(100);

            entity.HasIndex(wd => wd.WebhookId);
            entity.HasIndex(wd => wd.EventType);
            entity.HasIndex(wd => wd.IsSuccessful);
            entity.HasIndex(wd => wd.AttemptedAt);
        });
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Template d'email de bienvenue
        var welcomeTemplateId = Guid.NewGuid();
        modelBuilder.Entity<NotificationTemplate>().HasData(
            new NotificationTemplate
            {
                Id = welcomeTemplateId,
                Name = "candidate-welcome",
                Description = "Email de bienvenue pour les nouveaux candidats",
                Type = Core.Enums.NotificationType.Email,
                Subject = "Bienvenue sur ATS - {{CompanyName}}",
                HtmlContent = @"
                    <h1>Bienvenue {{CandidateName}} !</h1>
                    <p>Nous avons bien reçu votre candidature pour le poste de <strong>{{Position}}</strong>.</p>
                    <p>Nous reviendrons vers vous sous 48h.</p>
                    <p>Cordialement,<br>L'équipe {{CompanyName}}</p>
                ",
                TextContent = "Bienvenue {{CandidateName}} ! Nous avons bien reçu votre candidature pour le poste de {{Position}}. Nous reviendrons vers vous sous 48h. Cordialement, L'équipe {{CompanyName}}",
                Variables = @"{""CandidateName"": ""string"", ""Position"": ""string"", ""CompanyName"": ""string""}",
                Language = "fr",
                IsActive = true,
                Version = "1.0",
                CreatedAt = DateTime.UtcNow
            }
        );

        // Template de confirmation d'entretien
        var interviewTemplateId = Guid.NewGuid();
        modelBuilder.Entity<NotificationTemplate>().HasData(
            new NotificationTemplate
            {
                Id = interviewTemplateId,
                Name = "interview-confirmation",
                Description = "Confirmation d'entretien",
                Type = Core.Enums.NotificationType.Email,
                Subject = "Confirmation d'entretien - {{Position}}",
                HtmlContent = @"
                    <h1>Confirmation d'entretien</h1>
                    <p>Bonjour {{CandidateName}},</p>
                    <p>Nous confirmons votre entretien pour le poste de <strong>{{Position}}</strong>.</p>
                    <p><strong>Date :</strong> {{InterviewDate}}</p>
                    <p><strong>Heure :</strong> {{InterviewTime}}</p>
                    <p><strong>Lieu :</strong> {{Location}}</p>
                    <p>À bientôt !</p>
                ",
                TextContent = "Bonjour {{CandidateName}}, nous confirmons votre entretien pour le poste de {{Position}}. Date : {{InterviewDate}} à {{InterviewTime}}. Lieu : {{Location}}. À bientôt !",
                Variables = @"{""CandidateName"": ""string"", ""Position"": ""string"", ""InterviewDate"": ""string"", ""InterviewTime"": ""string"", ""Location"": ""string""}",
                Language = "fr",
                IsActive = true,
                Version = "1.0",
                CreatedAt = DateTime.UtcNow
            }
        );
    }

    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<BaseEntity>();

        foreach (var entry in entries)
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;
            }
        }
    }
}