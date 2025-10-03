# ATS Communication Hook - Guide de Développement

## 🚀 Démarrage Rapide

### Prérequis
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://www.docker.com/get-started)
- [Git](https://git-scm.com/)

### Installation

1. **Cloner le repository**
```bash
git clone https://github.com/nyx-ei/ats-com-hook.git
cd ats-com-hook
```

2. **Démarrer les services avec Docker**
```bash
# Démarrer PostgreSQL, Redis, RabbitMQ
docker-compose up -d postgres redis rabbitmq pgadmin

# Attendre que les services soient prêts (30 secondes)
sleep 30
```

3. **Restaurer les packages et compiler**
```bash
dotnet restore
dotnet build
```

4. **Créer les migrations (si nécessaire)**
```bash
# Installer EF Core tools si pas fait
dotnet tool install --global dotnet-ef

# Créer la migration initiale
cd src/ATS.ComHook.Api
dotnet ef migrations add InitialCreate --project ../ATS.ComHook.Infrastructure
```

5. **Lancer l'application**
```bash
cd src/ATS.ComHook.Api
dotnet run
```

L'API sera disponible sur :
- **Swagger UI** : http://localhost:5000
- **API** : http://localhost:5000/api

## 🔧 Services Disponibles

### Base de données PostgreSQL
- **Host** : localhost:5432
- **Database** : ats_comhook
- **User** : postgres
- **Password** : postgres

### pgAdmin (Interface Web PostgreSQL)
- **URL** : http://localhost:8080
- **Email** : admin@nyx-ei.com
- **Password** : admin123

### Redis
- **Host** : localhost:6379

### RabbitMQ
- **AMQP** : localhost:5672
- **Management UI** : http://localhost:15672
- **User/Pass** : guest/guest

## 📊 Endpoints API Principaux

### Notifications
```bash
# Lister les notifications
GET /api/notifications

# Créer une notification
POST /api/notifications
{
  "type": 1,
  "subject": "Test",
  "content": "Contenu du message",
  "recipient": "test@example.com"
}

# Récupérer une notification
GET /api/notifications/{id}

# Mettre à jour le statut
PATCH /api/notifications/{id}/status
{
  "status": 3
}
```

### Templates
```bash
# Lister les templates
GET /api/templates

# Récupérer un template par nom
GET /api/templates/by-name/{name}

# Créer un template
POST /api/templates
{
  "name": "test-template",
  "type": 1,
  "subject": "Test {{name}}",
  "htmlContent": "<h1>Hello {{name}}!</h1>"
}
```

## 🧪 Tests

```bash
# Tests unitaires
dotnet test tests/ATS.ComHook.Tests

# Avec coverage
dotnet test --collect:"XPlat Code Coverage"
```

## 📝 Migration de données

```bash
# Appliquer les migrations
dotnet ef database update --project src/ATS.ComHook.Infrastructure --startup-project src/ATS.ComHook.Api

# Créer une nouvelle migration
dotnet ef migrations add MigrationName --project src/ATS.ComHook.Infrastructure --startup-project src/ATS.ComHook.Api

# Supprimer la dernière migration
dotnet ef migrations remove --project src/ATS.ComHook.Infrastructure --startup-project src/ATS.ComHook.Api
```

## 🐳 Docker

```bash
# Démarrer tous les services
docker-compose up -d

# Voir les logs
docker-compose logs -f

# Arrêter les services
docker-compose down

# Nettoyer les volumes (attention : supprime les données)
docker-compose down -v
```

## 🔍 Debugging

### Visual Studio Code
1. Installer l'extension C# Dev Kit
2. Ouvrir le workspace
3. F5 pour lancer en debug

### Logs
Les logs sont configurés dans `appsettings.json` :
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Warning"
    }
  }
}
```

## 🚀 Déploiement

### Docker Build
```bash
# Construire l'image
docker build -t ats-comhook-api -f src/ATS.ComHook.Api/Dockerfile .

# Lancer le conteneur
docker run -p 5000:8080 \
  -e ConnectionStrings__DefaultConnection="Host=host.docker.internal;Database=ats_comhook;Username=postgres;Password=postgres;Port=5432" \
  ats-comhook-api
```

## 📚 Structure du Projet

```
ats-com-hook/
├── src/
│   ├── ATS.ComHook.Api/          # API Web ASP.NET Core
│   ├── ATS.ComHook.Core/         # Modèles et interfaces
│   └── ATS.ComHook.Infrastructure/ # EF Core, repositories
├── tests/
│   └── ATS.ComHook.Tests/        # Tests unitaires
├── scripts/
│   └── init-db.sql               # Script d'initialisation DB
├── docker-compose.yml            # Services Docker
└── README.md                     # Documentation
```

## 🤝 Contribution

1. Créer une branche feature : `git checkout -b feature/ma-fonctionnalite`
2. Commiter les changes : `git commit -am 'Ajouter ma fonctionnalité'`
3. Pusher la branche : `git push origin feature/ma-fonctionnalite`
4. Créer une Pull Request

## 📞 Support

- **Email** : dev@nyx-ei.com
- **Issues** : [GitHub Issues](https://github.com/nyx-ei/ats-com-hook/issues)