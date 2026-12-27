# TP1 : réponses

**Q2.** Avec `{month}` obligatoire, `/Movie/released/2020` ne correspond à aucune route : erreur 404.
On rend le paramètre optionnel avec `?` dans la route et le type `int?` dans l'action.

**Q3.** `{year:int:length(4)}` et `{month:int:range(1,12)?}` : une URL hors contraintes donne une 404.

**Q4.** `app.MapControllers()` active les contrôleurs à routes par attributs. Il n'est pas nécessaire ici,
car `MapControllerRoute()` les prend aussi en compte et ajoute en plus une route conventionnelle.

| Critère | Attributs | Conventionnel |
|---|---|---|
| Lisibilité | la route est à côté de l'action | vue d'ensemble dans Program.cs |
| Granularité | réglage action par action | règle globale |
| Maintenance | routes dispersées | un seul endroit à modifier |
| Usage | adapté aux API REST | adapté aux applications MVC avec vues |

**Q5.** Une vue n'accepte qu'une seule directive `@model`. Le ViewModel regroupe dans un seul objet
toutes les données nécessaires à la page, sans modifier les entités.
