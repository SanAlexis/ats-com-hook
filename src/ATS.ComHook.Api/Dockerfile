# Utiliser l'image officielle .NET 8 SDK pour la compilation
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copier les fichiers de solution et de projet
COPY *.sln .
COPY src/ATS.ComHook.Api/ATS.ComHook.Api.csproj src/ATS.ComHook.Api/
COPY src/ATS.ComHook.Core/ATS.ComHook.Core.csproj src/ATS.ComHook.Core/
COPY src/ATS.ComHook.Infrastructure/ATS.ComHook.Infrastructure.csproj src/ATS.ComHook.Infrastructure/
COPY tests/ATS.ComHook.Tests/ATS.ComHook.Tests.csproj tests/ATS.ComHook.Tests/

# Restaurer les dépendances
RUN dotnet restore

# Copier tout le code source
COPY . .

# Compiler l'application en mode Release
RUN dotnet build -c Release --no-restore

# Publier l'application
RUN dotnet publish src/ATS.ComHook.Api/ATS.ComHook.Api.csproj -c Release -o /app --no-restore

# Image de runtime finale
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Installer les outils requis pour la production
RUN apt-get update && apt-get install -y \
    curl \
    && rm -rf /var/lib/apt/lists/*

# Copier l'application compilée
COPY --from=build /app .

# Créer un utilisateur non-root pour la sécurité
RUN useradd -m -u 1001 appuser && chown -R appuser:appuser /app
USER appuser

# Exposer le port
EXPOSE 8080

# Variables d'environnement par défaut
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Point d'entrée
ENTRYPOINT ["dotnet", "ATS.ComHook.Api.dll"]