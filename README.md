Dettes connues:

- Une carte bloquée peut aller directement en « Done ».
- MarkAsDone, Reopen et RemoveBlocker sont publiques.
- L'ordre des colonnes dépend du OrderBy à chaque chargement (un repository réglera ça).
- Les tests d'intégration partagent une base et tournent sans parallélisme (Testcontainers plus tard).
- Mot de passe de dev en dur dans les tests.
- Les bloqueurs d'une carte appartiennent au même board
- Pas d'authentification pour le moment
