# Planner

[In English](README.md)

Planner est une application auto-hébergée, pour le Web et Android. Ses premières fonctions s’en viennent : pour l’instant,
c’est la base sur laquelle elles seront construites, une application Web et une application Android qui partagent leurs
pages, un serveur à vous, et des versions qui se rendent d’elles-mêmes aux applications.

## Votre vie privée

Planner tourne sur votre propre serveur et n’a pas encore de comptes. Les applications n’ont ni outil d’analyse ni
traceur : le serveur compte seulement combien d’installations et de navigateurs l’utilisent chaque jour, sans garder qui
ils sont ([Usage](docs/usage.md), en anglais).

## L’obtenir

- **Faites tourner votre serveur** avec Docker Compose ([Run it](docs/run-it.md)) ou sur TrueNAS
  ([Deploy](docs/deployment.md)).
- **L’application Android** est dans les [Releases](../../releases) du dépôt, et se met à jour d’elle-même. Au premier
  lancement, elle demande l’adresse de votre serveur.

## Documentation

La documentation technique est en anglais.

| | |
|---|---|
| [Run it](docs/run-it.md) | Tout démarrer avec Docker Compose. |
| [Develop](docs/development.md) | Compiler, tester et travailler sur les pages avec le rechargement à chaud. |
| [Architecture](docs/architecture.md) | Les projets et le rôle de chacun. |
| [Deploy](docs/deployment.md) | Les images publiées, TrueNAS, et le déploiement automatique de chaque push. |
| [Tous les guides](docs/README.md) | API, alertes, surveillance, usage, versions, dépendances et configuration. |

L’application Web et l’application Android ont leurs propres pages : [src/Planner.Web](src/Planner.Web/README.md) et
[src/Planner.Mobile](src/Planner.Mobile/README.md).
