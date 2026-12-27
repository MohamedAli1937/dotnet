# Frameworks de développement : TP1 à TP4

Travaux pratiques ASP.NET Core MVC.

## Contenu

| Dossier / fichier | Description |
|---|---|
| `TP1/` | MVC, routage et ViewModels (.NET 8), réponses dans `TP1/REPONSES.md` |
| `CinemaApp/` | TP2 à TP4 (.NET 10) : EF Core, seed, MongoDB, couches, Identity |
| `REPONSES_TP4.md` | Réponses aux questions Q1 à Q11 |

## Prérequis

- SDK .NET 10 (et le runtime .NET 8 pour le TP1)
- SQL Server LocalDB
- MongoDB sur `localhost:27017`
- Outil EF Core : `dotnet tool install --global dotnet-ef`

## Lancer le TP1

```bash
cd TP1
dotnet run
```

Adresse : http://localhost:5000

## Lancer CinemaApp (TP2 à TP4)

```bash
cd CinemaApp
dotnet restore

# Compte administrateur (non versionné)
dotnet user-secrets set "Admin:Email" "admin@cinema.local"
dotnet user-secrets set "Admin:Password" "<mot de passe>"

# Bases de données
dotnet ef database update --context CatalogDbContext
dotnet ef database update --context RentalDbContext
dotnet ef database update --context AppIdentityDbContext

dotnet run
```

L'adresse s'affiche dans la console (`Now listening on: ...`).
Le mot de passe doit contenir au moins 8 caractères, avec majuscule, minuscule, chiffre et caractère spécial.

## Architecture

`Controller → Service → Repository → DbContext`

| Contexte | Base | Données |
|---|---|---|
| `CatalogDbContext` | `CinemaDb` | films, genres |
| `RentalDbContext` | `CinemaRentalDb` | clients, abonnements, locations |
| `AppIdentityDbContext` | `CinemaIdentityDb` | utilisateurs, rôles |

Les avis sont stockés dans MongoDB (`CinemaReviews`).

## Droits d'accès

| Action | Accès |
|---|---|
| Liste et détails des films | tous |
| Louer un film, Mes locations | utilisateur connecté |
| Gérer les films, créer un genre, voir clients et utilisateurs | Admin |
