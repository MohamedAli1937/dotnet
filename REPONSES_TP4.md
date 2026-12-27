# TP4 : réponses

**Q1.** `GenericRepository<T>` demande un `DbContext`. Seuls les types dérivés (Catalog, Rental, Identity) sont enregistrés, d'où `InvalidOperationException`. Avec plusieurs contextes, le conteneur ne peut pas deviner lequel injecter. Solution : une sous-classe par contexte (`CatalogRepository<T>`, `RentalRepository<T>`), enregistrée entité par entité. L'alternative `GenericRepository<T, TContext>` évite les sous-classes, mais expose le contexte dans les services.

**Q2.** Le repository expose `SaveChangesAsync`, mais c'est le service qui décide quand l'appeler, car lui seul connaît l'opération métier complète. Un Unit of Work conviendrait pour un seul contexte, mais ne rend pas atomiques deux bases.

**Q3.** `IReviewRepository` n'hérite pas du générique : MongoDB n'a ni `DbSet`, ni suivi des entités, ni `SaveChanges`, et l'identifiant et les requêtes diffèrent.

**Q4.** Les deux contextes sont deux modèles et deux connexions : EF Core ne peut pas composer leur jointure en une requête. On lit les locations, puis les films avec `ids.Contains(...)` (2 requêtes). Une requête par location serait le problème N+1.

**Q5.** Un singleton ne peut pas consommer un service scoped. En développement, la validation lève « Cannot consume scoped service from singleton ». Sans validation, le DbContext reste captif : partagé entre requêtes, non thread-safe, données périmées (captive dependency).

**Q6.** Contexte dédié `AppIdentityDbContext` : l'authentification est indépendante du catalogue et de la location, avec sa base et ses migrations. `CustomerId` n'a pas de clé étrangère, car SQL Server n'en permet pas entre deux bases.

**Q7.** Si `UseAuthorization` précède `UseAuthentication`, l'utilisateur n'est pas encore identifié lors du contrôle : même connecté, il est renvoyé vers la connexion. (À tester et capturer.)

**Q8.** L'utilisateur peut exister sans client. Compensation : supprimer l'utilisateur (la suppression peut aussi échouer). Création paresseuse (choisie) : on tente à l'inscription, puis à la première location. Limite : un client orphelin reste possible si la mise à jour de l'utilisateur échoue. Le client est placé dans la base de location (modèle du TP3), et non dans le catalogue.

**Q9.** Non connecté : 302 vers `/Identity/Account/Login`. Connecté sans le rôle : 302 vers `/Identity/Account/AccessDenied`. Une API renverrait 401 et 403.

**Q10.** A et B lisent `IsAvailable = true`, puis écrivent tous deux `false` et créent chacun une location. Avec `[ConcurrencyCheck]`, l'UPDATE exige que l'ancienne valeur soit encore `true` : le second modifie 0 ligne, `DbUpdateConcurrencyException` est levée, et il reçoit un message sans location créée.

**Q11.** Sans contrôle, changer l'id dans `/Rental/Details/5` montre la location d'un autre client. Correction : `GetOwnedAsync` filtre aussi sur le client courant (sinon 404). C'est une faille IDOR (Broken Object Level Authorization).

## Requête 4 : SQL généré
Coller le SQL affiché dans la console par `GetAvailableByGenreAsync`. `Skip/Take` devient `OFFSET ... FETCH NEXT`. Avec un `ToList()` placé avant `Where/Skip/Take`, le SQL lit toute la table et le filtrage se fait en mémoire.

## Captures des scénarios 1 à 8

## Ce qui n'a pas marché et comment je l'ai résolu
