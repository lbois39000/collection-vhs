# Projet Collection VHS

Développement web avec GitHub Copilot App · 3–6 décembre 2026

Je voulais partager une collection de VHS à vendre. À partir d’un inventaire Excel issu de photos de mes étagères, j’ai développé une application web en C# et ASP.NET Core. Le catalogue présente 95 entrées par catégorie, avec leurs affiches, leurs crédits et leur prix lorsqu’il est renseigné.

## Développer avec GitHub Copilot App

J’ai défini les parcours et les comportements à obtenir, puis confié des tâches ciblées à GitHub Copilot App. J’ai vérifié les résultats avec les tests et dans le navigateur, et précisé les consignes quand le rendu ou la navigation ne correspondaient pas à la maquette.

**Inscription et connexion.** J’ai demandé la création des pages ASP.NET Identity et défini les règles de validation. J’ai fait écrire des tests xUnit pour les e-mails valides et invalides, les mots de passe identiques ou différents et la redirection après connexion.

**De la maquette au catalogue.** J’ai fourni les maquettes HTML/CSS issues du PowerPoint comme référence. Après avoir vérifié une première page, j’ai demandé de généraliser la solution aux 28 pages de catégories avec un modèle de carte Razor commun. Les fiches sont alimentées par MySQL et la navigation présente jusqu’à quatre titres par page.

**Données et affiches.** J’ai préparé l’import du catalogue, puis fait évoluer le modèle de données avec EF Core pour intégrer les catégories, les années, les réalisateurs, les distributions et les noms d’affiches. Une route de lecture des images est réservée aux utilisateurs connectés.

## Exemple de validation dans le navigateur

Lors d’un premier essai, la maquette avait été intégrée à la page d’accueil publique. J’ai reproduit le problème dans Chrome et reformulé le parcours attendu. La page Collection VHS devait être accessible après connexion, depuis le lien réservé aux utilisateurs authentifiés. La correction est passée par une page Razor dédiée et des tests de redirection.

## Du code à la livraison

Tests, documentation et CI/CD

## Vérifier le comportement de l’application

Le journal du projet compte 21 tests réussis après l’intégration des pages du catalogue. J’ai complété ces tests par des essais dans le navigateur et des vérifications de routes sur une instance isolée. Cette vérification a permis de distinguer les routes de la nouvelle version des réponses 404 renvoyées par une ancienne instance encore en cours d’exécution.

## Automatiser la livraison

J’ai ajouté un workflow GitHub Actions pour compiler et tester les pull requests, puis déployer après validation sur la branche principale. Le workflow prévoit un redémarrage ciblé du service, un contrôle via /health et un retour à la version précédente si le contrôle échoue. L’application fonctionne avec MySQL sur un serveur Linux Hetzner, derrière Nginx.

## Outils utilisés

**Développement.** C#, .NET 10, ASP.NET Core, Razor Pages, ASP.NET Identity, Entity Framework Core et MySQL.

**Assistance et qualité.** GitHub Copilot App pour l’implémentation, xUnit pour les tests et Visual Studio Code pour le YAML et le Markdown. ChatGPT a servi à préparer le catalogue et les maquettes, et Claude à explorer des choix techniques et à préparer le workflow de livraison.

## Évolutions prévues

Ajouter un rôle administrateur pour modifier les annonces, enrichir les fiches avec un synopsis, faciliter l’accès direct aux catégories et étendre le catalogue à d’autres supports.

## Liens

[Dépôt GitHub](https://github.com/lbois39000/collection-vhs)  ·  [Site Collection VHS](https://collection-vhs.fr)  ·  [Journal de développement](https://lbois.mataroa.blog)
