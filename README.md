# Trip Planner

Platformă pentru planificarea călătoriilor în grup (excursii, city break-uri, tabere): cine vine, ce este de făcut, cine se ocupă de fiecare lucru și până când.

Proiect pentru laboratorul de Dezvoltarea Aplicațiilor Web, FMI, anul 2, 2026-2027.

**Echipa:** Dobrin Mihai (252) și Toma Rareș (252)

## Tehnologii

- ASP.NET Core 10 MVC
- Entity Framework Core 10.0.14 cu SQL Server LocalDB
- ASP.NET Core Identity (roluri Admin și User)
- Bootstrap 5 și Bootstrap Icons

## Cerințele alese

Din enunț am ales 4 cerințe principale, implementate complet:

| Cerință | Ce face | Responsabil |
| --- | --- | --- |
| 3. Crearea și gestionarea călătoriilor | creare, editare, ștergere, lista mea, pagina călătoriei | Mihai |
| 4. Gestionarea participanților | organizatorul adaugă și elimină participanți | Mihai |
| 5. Crearea și gestionarea activităților | CRUD activități, imagine încărcată, video YouTube/Vimeo | Rareș |
| 6. Atribuirea activităților și statusul | responsabil, status, „Activitățile mele” | Mihai |

În plus: tipurile de utilizatori și rolurile (cerința 1) și pagina de prezentare (cerința 2).

## Pornire

1. Deschide `TripPlanner.slnx` în Visual Studio.
2. În Package Manager Console: `Update-Database`.
3. Rulează proiectul. La prima pornire, `SeedData` creează rolurile, utilizatorii, 3 călătorii și 5 activități.

## Conturi de test

| Email | Parolă | Rol |
| --- | --- | --- |
| admin@test.com | Admin1! | Admin |
| ana@test.com | User1! | User (organizează „City break la Roma”) |
| bogdan@test.com | User1! | User (organizează „Excursie în Munții Bucegi”) |
| cristina@test.com | User1! | User (organizează „Târgul de Crăciun din Viena”) |

## Structura

```
TripPlanner/
  Controllers/   Home, Trips, Participants, Assignments (+ Activities)
  Data/          ApplicationDbContext, SeedData
  Migrations/    migrațiile EF Core (se urcă întotdeauna pe Git)
  Models/        ApplicationUser, Trip, TripParticipant, TripActivity, ActivityStatus
  Views/         câte un folder pentru fiecare controller + Shared
docs/
  TESTARE.md     scenariile testate
  diagrame/      diagrama E-R și diagrama conceptuală (.png + sursa .dot)
  screenshots/   capturi din aplicație și din Trello
```

## Baza de date

![Diagrama E-R](docs/diagrame/diagrama-er.png)

![Diagrama conceptuală](docs/diagrame/diagrama-conceptuala.png)

## Cum lucrăm pe Git

- `main` conține doar cod care merge.
- Fiecare funcționalitate se face pe un branch separat (`feature/...`) și intră în `main` printr-un merge.
- Înainte de `Add-Migration` facem `git pull`. O singură persoană creează o migrație o dată.
- Folderul `Migrations`, cu snapshot-ul, se urcă întotdeauna pe Git.
