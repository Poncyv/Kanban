# Kanban

Un Kanban simple où une carte peut en bloquer une autre. Projet personnel pour pratiquer .NET moderne : domaine testé en TDD, persistance EF Core, API minimale, puis interface Blazor.

![Le board Kanban avec une carte bloquée par deux autres](docs/board.png)
*Exemple avec les tâches d'un projet de jeu vidéo sous Godot.*

## Règles métier

- Une carte est **bloquée** tant qu'au moins un de ses bloqueurs n'est pas terminé.
- Une carte bloquée ne peut pas passer en « In Progress » ni arriver dans la dernière colonne.
- Pas de cycle : une carte ne peut pas se bloquer elle-même, ni directement ni indirectement.
- Pas de doublon : le même bloqueur ne peut pas être ajouté deux fois à une carte.
- La dernière colonne du board signifie « terminé » : y déplacer une carte la marque comme faite, l'en sortir la rouvre.
- Supprimer une carte libère celles qu'elle bloquait.

## Stack

.NET 10, EF Core, PostgreSQL (Docker), xUnit, ASP.NET Core minimal API.

## Prérequis

- .NET 10 SDK
- Docker
- L'outil `dotnet-ef` : `dotnet tool install --global dotnet-ef`

## Lancer le projet

```bash
docker compose up -d
dotnet ef database update --project Kanban.Infrastructure --startup-project Kanban.Api
dotnet run --project Kanban.Api
```

Lancer les tests :

```bash
dotnet test
```

## API

| Méthode | Route | Rôle |
|---|---|---|
| POST | `/boards` | Crée un board |
| GET | `/boards/{id}` | Lit un board avec ses colonnes et ses cartes |
| POST | `/boards/{boardId}/cards` | Ajoute une carte |
| POST | `/boards/{boardId}/cards/{cardId}/move` | Déplace une carte |
| POST | `/boards/{boardId}/cards/{cardId}/blockers` | Ajoute un bloqueur |
| DELETE | `/boards/{boardId}/cards/{cardId}` | Supprime une carte |

Des exemples de requêtes se trouvent dans `Kanban.Api/Kanban.Api.http`.

## Dettes connues

- `MarkAsDone`, `Reopen` et `RemoveBlocker` sont publiques.
- Le nom de colonne « In Progress » est écrit en dur dans le domaine.
- Les tests d'intégration tournent sans parallélisme (Testcontainers plus tard).
- L'API n'accepte que des bloqueurs du même board (elle cherche la carte dans les colonnes du board), mais le domaine ne le vérifie pas lui-même.
- Pas d'authentification pour le moment.
- Un board à une seule colonne : la première colonne est aussi la dernière, ce cas n'est pas géré.
- Mot de passe de dev en clair dans `appsettings.json` et dans les tests. La production utilisera une variable d'environnement.
