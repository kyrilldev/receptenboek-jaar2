# Receptenboek

Een consoleapplicatie in C# om recepten te beheren, te doorzoeken en om te rekenen naar het aantal personen. Gemaakt voor het vak OOSDD in het tweede jaar van HBO-ICT aan Windesheim Almere.

[![tests](https://github.com/kyrilldev/receptenboek-jaar2/actions/workflows/tests.yml/badge.svg)](https://github.com/kyrilldev/receptenboek-jaar2/actions/workflows/tests.yml)

## Wat het kan

- Recepten bekijken, toevoegen en verwijderen
- Zoeken op naam, omschrijving of ingrediënt
- Hoeveelheden en kcal omrekenen naar 1 tot 100 personen
- Plantaardige alternatieven gebruiken, inclusief aangepaste kcal
- Recepten bewaren in een JSON-bestand; bij een beschadigd bestand laadt de app de standaardrecepten

## Opbouw

| Laag | Inhoud |
| --- | --- |
| `Domain` | Recepten, ingrediënten en bereidingsstappen, met een factory voor de recepttypen |
| `Application` | De repository-interface en de service voor statistieken |
| `Infrastructure` | Opslag in JSON |
| `Presentation` | Het consolemenu en de weergave |
| `Receptenboek.Tests` | Unittests met xUnit |

Het domeinmodel staat in [`docs/ontwerp/Domeinmodel.png`](docs/ontwerp/Domeinmodel.png).

## Zelf draaien

Je hebt de .NET 9 SDK nodig.

```bash
git clone https://github.com/kyrilldev/receptenboek-jaar2.git
cd receptenboek-jaar2
dotnet run --project Receptenboek.csproj
dotnet test Receptenboek.sln
```

## Werkwijze

Het project volgt Gitflow. Wijzigingen gaan via pull requests, niet rechtstreeks naar `main` of `develop`.

- `main` bevat stabiele, geteste code
- `develop` brengt afgeronde onderdelen samen
- `feature/<usecase-id>-<beschrijving>` start vanaf `develop` en gaat daar via een pull request naar terug
- `release/vX.Y.Z` start vanaf `develop` en gaat naar `main` en `develop`
- `hotfix/vX.Y.Z` start vanaf `main` en gaat naar `main` en `develop`

Commits volgen Conventional Commits: `feat`, `fix`, `test`, `docs` en `refactor`.
