-- Script d'initialisation de la base de données ATS ComHook
-- Ce script est exécuté automatiquement lors du premier démarrage de PostgreSQL

-- Créer des extensions utiles
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pg_trgm";

-- Créer un utilisateur pour l'application (optionnel)
-- CREATE USER ats_app WITH PASSWORD 'ats_app_password';
-- GRANT ALL PRIVILEGES ON DATABASE ats_comhook TO ats_app;

-- Message de confirmation
SELECT 'Base de données ATS ComHook initialisée avec succès' as message;