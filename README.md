# Receptenboek

Repository voor het project OOSDD Periode 1. Beheert recepten, bereidingsstappen, ingrediënten en statistieken binnen een gelaagde C# console-architectuur.

Documentatie (canvassen, requirements, code reviews) staat in de GitLab-wiki van dit project (**Plan → Wiki**).

---

## Branching-strategie (Gitflow)

Binnen dit project werken we volgens Gitflow. Direct pushen naar `main` of `develop` is niet toegestaan; alle codewijzigingen verlopen via merge requests.

### Vaste branches
* **`main`**: Bevat uitsluitend stabiele, geteste code voorzien van een tag.
* **`develop`**: Centrale integratiebranch voor afgeronde functionaliteiten.

### Tijdelijke branches
* **`feature/<id>-<korte-beschrijving>`**
  * Bronbranch: `develop`
  * Doelbranch: `develop` (via merge request)
  * Voorbeeld: `feature/feat-05-json-persistentie`
* **`release/vX.Y.Z`**
  * Bronbranch: `develop`
  * Doelbranch: `main` (inclusief tag) én `develop`
* **`hotfix/vX.Y.Z`**
  * Bronbranch: `main`
  * Doelbranch: `main` én `develop`

---

## Commit-standaarden

We volgen Conventional Commits: `type(scope): beschrijving`
* `feat:` Nieuwe functionaliteit (bijv. `feat(zoeken): toon melding bij onbekend recept (REQ-07)`)
* `fix:` Bugfix (bijv. `fix: null reference bij leeg ingredient afvangen`)
* `test:` Tests toevoegen of aanpassen (bijv. `test: unittests voor ReceptenStatistiekService`)
* `docs:` Wijzigingen in documentatie (bijv. `docs: readme bijwerken`)
* `refactor:` Code herstructureren zonder functionele impact

Noem waar mogelijk het Feature/US/REQ/AC-id in de commit.

---

## Merge request-proces

1. **Aanmaken:** Open een merge request vanaf de feature-branch naar `develop`.
2. **Documenteren:** Koppel het issue of requirement-id, vat de wijzigingen samen en verwijs naar de tests.
3. **Validatie:** `dotnet build` en `dotnet test` slagen zonder fouten.
4. **Peer review:** Minimaal één teamlid controleert de code op SRP, modulariteit en code smells. Feedback wordt verwerkt in het merge request.
5. **Afronding:** Na goedkeuring wordt het merge request gemerged en de feature-branch verwijderd.

---

## Lokale configuratie

### Vereisten
* .NET SDK 9.0
* Visual Studio 2022 of JetBrains Rider

### Setup
```bash
git clone https://gitlab.windesheim.nl/org.hbo-ict/se/oosdd/v26_almere/leerteams/b7/kyrill-oosterveen-s1221704.git
cd kyrill-oosterveen-s1221704
dotnet build
dotnet test
```
