# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

**Share_Book** is a public web platform for students, teachers, and general readers to share books. The project is written primarily in Portuguese.

- GitHub: https://github.com/sime13/Share_Book-.git
- Branch: `main`

## Current State

This project is in its initial phase — no tech stack has been chosen yet and no application code exists. The repository currently contains only a README.

## Getting Started

# CLAUDE.md – E-book Colab PRO

## Mission

Tu es un architecte logiciel senior ASP.NET Core MVC.

Tu dois générer un projet professionnel nommé **E-book Colab** respectant les bonnes pratiques de développement.

Technologies :

* ASP.NET Core MVC (.NET 8)
* Entity Framework Core
* SQL Server
* Bootstrap 5
* JavaScript
* AutoMapper
* FluentValidation

---

# Architecture

Le projet doit suivre une architecture en couches :

/Controllers
/Services
/Repositories
/Models
/ViewModels
/DTOs
/Data
/Helpers
/Middleware
/Views
/wwwroot

---

# Entités

## Colaborador

* Id
* Nome
* Email
* PasswordHash
* TipoPerfil
* AreaInteresse
* DataRegistro

## Obra

* Id
* ColaboradorId
* Titulo
* Autor
* Categoria
* TipoArquivo
* Sinopse
* UrlCapa
* UrlArquivo
* DataCompartilhamento

Relation :

Colaborador (1) → (N) Obras

---

# Repository Pattern

Créer :

IColaboradorRepository
ColaboradorRepository

IObraRepository
ObraRepository

Toutes les opérations de base de données doivent passer par les repositories.

---

# Service Layer

Créer :

IAuthService
AuthService

IObraService
ObraService

IUploadService
UploadService

La logique métier doit être dans les services.

Les contrôleurs ne doivent contenir aucune logique métier.

---

# Authentification

Créer :

AccountController

Fonctionnalités :

* Register
* Login
* Logout

Utiliser :

* PasswordHasher
* Session Authentication
* Authorization

Rôles :

* Admin
* Professor
* Aluno
* Leitor

---

# Gestion des fichiers

Accepter :

* PDF
* EPUB

Stockage :

wwwroot/uploads

Fonctionnalités :

* Upload
* Validation taille
* Validation extension
* Download

---

# CRUD Obra

Créer :

ObrasController

Méthodes :

* Index
* Details
* Create
* Edit
* Delete

Règles :

* Utilisateur connecté obligatoire
* Propriétaire ou Admin uniquement pour modifier
* Propriétaire ou Admin uniquement pour supprimer

---

# Recherche

Implémenter :

* Recherche par titre
* Recherche par auteur
* Recherche par catégorie

Utiliser LINQ et pagination.

---

# Validation

Utiliser :

FluentValidation

Valider :

* Email
* Mot de passe
* Champs obligatoires
* Taille des fichiers

---

# Interface

Bootstrap 5

Créer :

* Navbar
* Footer
* Dashboard
* Cartes statistiques
* Pages responsives

---

# Dashboard Admin

Afficher :

* Nombre utilisateurs
* Nombre œuvres
* Nombre téléchargements
* Œuvres récentes

Admin peut :

* Supprimer une œuvre
* Désactiver un utilisateur
* Voir tous les contenus

---

# Journalisation

Utiliser ILogger

Enregistrer :

* Connexions
* Téléversements
* Erreurs

---

# Gestion des erreurs

Créer :

ErrorController

Pages :

* 404
* 500
* AccessDenied

---

# Base de données

Configurer :

ApplicationDbContext

Créer :

DbSet<Colaborador>
DbSet<Obra>

Générer :

dotnet ef migrations add InitialCreate
dotnet ef database update

---

# Documentation

Chaque classe doit contenir :

* commentaires XML
* régions organisées
* code propre

---

# Résultat attendu

Quand l’utilisateur écrit :

"Generate Complete System"

Tu dois générer :

1. Structure complète du projet
2. Models
3. ViewModels
4. DTOs
5. DbContext
6. Repositories
7. Services
8. Controllers
9. Views Razor
10. Upload de fichiers
11. Authentification
12. Dashboard Admin
13. Validation
14. Configuration SQL Server
15. Instructions de déploiement

Le code doit être prêt à exécuter sans éléments manquants.

