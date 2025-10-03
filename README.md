# ATS Communication Hook

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-Commercial-red?style=for-the-badge)](#license)
[![Version](https://img.shields.io/badge/Version-1.0.0-blue?style=for-the-badge)](https://github.com/nyx-ei/ats-com-hook)

> Service de communication et de notification haute performance pour l'écosystème ATS (Applicant Tracking System)

## 📋 Description

**ATS Communication Hook** est un microservice .NET Core conçu pour gérer l'ensemble des communications et notifications du système ATS. Il fournit une infrastructure robuste et scalable pour :

- 📧 **Notifications par email** (candidats, recruteurs, managers)
- 📱 **Notifications push** en temps réel
- 🔔 **Alertes système** et notifications métier
- 📊 **Webhook management** pour les intégrations tierces
- 🚀 **Communication asynchrone** entre services
- 📈 **Analytics et reporting** des communications

## 🏗️ Architecture

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   ATS Core      │────│  Com Hook API   │────│  Notification   │
│   Services      │    │                 │    │   Providers     │
└─────────────────┘    └─────────────────┘    └─────────────────┘
                              │
                              ▼
                       ┌─────────────────┐
                       │   Message Queue │
                       │   (RabbitMQ)    │
                       └─────────────────┘
```

### Composants principaux

- **API Gateway** : Point d'entrée unique pour toutes les communications
- **Message Processor** : Traitement asynchrone des notifications
- **Template Engine** : Gestion des templates d'emails/SMS personnalisés
- **Provider Manager** : Abstraction pour différents fournisseurs (SendGrid, Twilio, etc.)
- **Analytics Engine** : Suivi et métriques des communications

## 🚀 Technologies

- **.NET 8.0** - Framework principal
- **ASP.NET Core** - API Web
- **Entity Framework Core** - ORM et gestion de données
- **RabbitMQ** - Message broker
- **Redis** - Cache et sessions
- **SignalR** - Communications temps réel
- **Swagger/OpenAPI** - Documentation API
- **Docker** - Containerisation
- **Azure Service Bus** - Queue cloud (optionnel)

## 📦 Installation

### Prérequis

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (pour les dépendances)
- [PostgreSQL](https://www.postgresql.org/) ou [SQL Server](https://www.microsoft.com/sql-server)
- [RabbitMQ](https://www.rabbitmq.com/)
- [Redis](https://redis.io/)

### Installation rapide

```bash
# Cloner le repository
git clone https://github.com/nyx-ei/ats-com-hook.git
cd ats-com-hook

# Restaurer les dépendances
dotnet restore

# Configurer la base de données
dotnet ef database update

# Démarrer les services avec Docker
docker-compose up -d

# Lancer l'application
dotnet run --project src/ATS.ComHook.Api
```

### Configuration

Copier le fichier `appsettings.example.json` vers `appsettings.json` et configurer :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=AtsComHook;...",
    "Redis": "localhost:6379",
    "RabbitMQ": "amqp://localhost:5672"
  },
  "EmailSettings": {
    "Provider": "SendGrid",
    "ApiKey": "your-api-key"
  },
  "SmsSettings": {
    "Provider": "Twilio",
    "AccountSid": "your-account-sid",
    "AuthToken": "your-auth-token"
  }
}
```

## 🔧 Utilisation

### API Endpoints

```http
POST /api/notifications/email
POST /api/notifications/sms
POST /api/notifications/push
GET  /api/notifications/{id}/status
POST /api/webhooks/register
GET  /api/analytics/reports
```

### Exemple d'envoi d'email

```csharp
var emailRequest = new EmailNotificationRequest
{
    To = "candidate@example.com",
    TemplateId = "interview-confirmation",
    Data = new { 
        CandidateName = "Jean Dupont",
        InterviewDate = DateTime.Now.AddDays(3),
        Position = "Développeur Senior"
    }
};

await comHookClient.SendEmailAsync(emailRequest);
```

### Webhook Integration

```csharp
// Enregistrer un webhook
await comHookClient.RegisterWebhookAsync(new WebhookRequest
{
    Url = "https://your-app.com/webhooks/notifications",
    Events = new[] { "email.sent", "email.delivered", "email.failed" },
    Secret = "your-webhook-secret"
});
```

## 📊 Monitoring & Analytics

Le service fournit des métriques détaillées :

- Taux de livraison des emails/SMS
- Temps de traitement des notifications
- Erreurs et retry patterns
- Utilisation par type de notification
- Performance des templates

Dashboard disponible sur : `http://localhost:5000/dashboard`

## 🔒 Sécurité

- **JWT Authentication** pour l'API
- **Rate limiting** pour prévenir les abus
- **Encryption** des données sensibles
- **GDPR compliance** pour la gestion des données personnelles
- **Audit logging** de toutes les communications

## 🧪 Tests

```bash
# Tests unitaires
dotnet test src/ATS.ComHook.Tests

# Tests d'intégration
dotnet test src/ATS.ComHook.IntegrationTests

# Coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 🚢 Déploiement

### Docker

```bash
docker build -t ats-com-hook .
docker run -p 5000:80 ats-com-hook
```

### Azure/AWS

Configurations prêtes pour le déploiement cloud avec :
- Azure App Service
- AWS ECS/Fargate
- Kubernetes

## 🤝 Contribution

Ce projet fait partie de l'écosystème ATS commercial de NYX-EI. Pour toute contribution :

1. Contactez l'équipe de développement
2. Respectez les coding standards .NET
3. Ajoutez des tests pour toute nouvelle fonctionnalité
4. Documentez les changements d'API

## 📞 Support

- **Documentation** : [Wiki du projet](https://github.com/nyx-ei/ats-com-hook/wiki)
- **Issues** : [GitHub Issues](https://github.com/nyx-ei/ats-com-hook/issues)
- **Contact** : dev@nyx-ei.com

## 🗺️ Roadmap

- [ ] Support des notifications WhatsApp Business
- [ ] Intelligence artificielle pour l'optimisation des templates
- [ ] Multi-tenant architecture
- [ ] Support des communications vidéo/voice
- [ ] Dashboard analytics avancé
- [ ] API GraphQL

---

Développé avec ❤️ par l'équipe [NYX-EI](https://github.com/nyx-ei)
