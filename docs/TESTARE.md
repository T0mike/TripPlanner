# Testare

Fiecare scenariu e rulat manual în browser, pe baza de date creată de `SeedData`. Rezultatul așteptat e scris înainte de test; o căsuță bifată înseamnă că rezultatul obținut a fost cel așteptat.

## Mihai: cerințele 1, 2, 3, 4, 6

Testat pe 13.12.2026.

| # | Cont | Pași | Rezultat așteptat | OK | Captură |
| --- | --- | --- | --- | --- | --- |
| T01 | vizitator | deschide pagina principală | descriere, avantaje, 3 călătorii din baza de date, testimoniale, butoane Register / Login | [x] |  |
| T02 | vizitator | deschide „Călătoriile mele” scriind `/Trips` | redirect la Login (`[Authorize]`) | [ ] | |
| T03 | ana | Călătoriile mele | Roma cu badge „Organizator”, Bucegi și Viena cu „Participant” | [x] |  |
| T04 | ana | Călătorie nouă → trimite formularul gol | mesaj sub fiecare câmp obligatoriu, nimic salvat | [x] |  |
| T05 | ana | data de sfârșit 18.02.2027, de început 20.02.2027 | „Data de sfârșit nu poate fi înaintea datei de început” (validare pe server) | [x] |  |
| T06 | ana | completează corect și trimite | redirect la pagina călătoriei, mesaj „Călătoria a fost creată”, Ana e organizator | [x] | |
| T07 | ana | pe călătoria nouă: adaugă bogdan | apare în listă, nu mai apare în dropdown, mesaj de confirmare | [x] |  |
| T08 | ana | elimină participantul bogdan | dispare din listă, revine în dropdown | [x] | |
| T09 | ana | Editează → schimbă titlul | titlul nou pe pagină, mesaj „Călătoria a fost modificată” | [x] | |
| T10 | ana | Șterge → confirmă | călătoria dispare din listă, mesaj „Călătoria a fost ștearsă” | [x] | |
| T11 | ana | deschide „Excursie în Munții Bucegi” (organizator bogdan) | detalii vizibile, fără butoane de editare, ștergere sau gestionare participanți | [x] |  |
| T12 | ana | scrie `/Trips/Edit/2` | redirect la listă, „Doar organizatorul poate modifica această călătorie” | [x] |  |
| T13 | admin | Călătoriile mele | toate călătoriile, cu butoanele de gestionare pe fiecare | [ ] |  |
| T14 | ana | Roma → schimbă responsabilul „Vizită la Muzeele Vaticanului” în bogdan | salvat, mesaj „Activitatea a fost atribuită” | [x] |  |
| T15 | ana | Roma → schimbă statusul unei activități | statusul nou salvat | [x] | |
| T16 | ana | Activitățile mele | activitățile atribuite ei („Rezervarea cabanei”, Bucegi) | [x] |  |
| T17 | bogdan | schimbă statusul „Rezervarea cazării” | salvat, rămâne pe „Activitățile mele” | [ ] | |
| T18 | ana | Bucegi (doar participant) | status modificabil doar la „Rezervarea cabanei”, atribuită ei; la cealaltă, doar badge | [x] | |
| T19 | ana | POST manual la `/Assignments/ChangeStatus` pe o activitate neatribuită ei, din altă călătorie | refuzat cu mesaj, statusul nu se schimbă | [x] | |
| T20 | ana | POST manual la `/Assignments/Assign` cu un user care nu e în călătorie | refuzat, „Activitatea poate fi atribuită doar cuiva din călătorie” | [x] | |

## Rareș: cerința 5

| # | Cont | Pași | Rezultat așteptat | OK | Captură |
| --- | --- | --- | --- | --- | --- |
| | | | | | |

## Trello

![Board-ul la finalul Sprintului 2, partea lui Mihai](screenshots/12-trello-sprint2.png)
