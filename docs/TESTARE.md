# Testare

Fiecare scenariu e rulat manual în browser, pe baza de date creată de `SeedData`. Rezultatul așteptat e scris înainte de test; o căsuță bifată înseamnă că rezultatul obținut a fost cel așteptat.

## Mihai: cerințele 1, 2, 3, 4, 6

Testat pe 13.12.2026; capturile sunt din 14.12.2026.

| # | Cont | Pași | Rezultat așteptat | OK | Captură |
| --- | --- | --- | --- | --- | --- |
| T01 | vizitator | deschide pagina principală | descriere, avantaje, 3 călătorii din baza de date, testimoniale, butoane Register / Login | [x] | [01](screenshots/01-prezentare.png) |
| T02 | vizitator | deschide „Călătoriile mele” scriind `/Trips` | redirect la Login (`[Authorize]`) | [x] | |
| T03 | ana | Călătoriile mele | Roma cu badge „Organizator”, Bucegi și Viena cu „Participant” | [x] | [02](screenshots/02-calatoriile-mele.png) |
| T04 | ana | Călătorie nouă → trimite formularul gol | mesaj sub fiecare câmp obligatoriu, nimic salvat | [x] | [03](screenshots/03-validare-formular-gol.png) |
| T05 | ana | data de sfârșit 18.02.2027, de început 20.02.2027 | „Data de sfârșit nu poate fi înaintea datei de început” (validare pe server) | [x] | [04](screenshots/04-validare-date.png) |
| T06 | ana | completează corect și trimite | redirect la pagina călătoriei, mesaj „Călătoria a fost creată”, Ana e organizator | [x] | |
| T07 | ana | pe călătoria nouă: adaugă bogdan | apare în listă, nu mai apare în dropdown, mesaj de confirmare | [x] | [06](screenshots/06-participant-adaugat.png) |
| T08 | ana | elimină participantul bogdan | dispare din listă, revine în dropdown | [x] | |
| T09 | ana | Editează → schimbă titlul | titlul nou pe pagină, mesaj „Călătoria a fost modificată” | [x] | |
| T10 | ana | Șterge → confirmă | călătoria dispare din listă, mesaj „Călătoria a fost ștearsă” | [x] | |
| T11 | ana | deschide „Excursie în Munții Bucegi” (organizator bogdan) | detalii vizibile, fără butoane de editare, ștergere sau gestionare participanți | [x] | [08](screenshots/08-pagina-calatoriei-participant.png) |
| T12 | ana | scrie `/Trips/Edit/2` | redirect la listă, „Doar organizatorul poate modifica această călătorie” | [x] | [07](screenshots/07-acces-interzis.png) |
| T13 | admin | Călătoriile mele | toate călătoriile, titlul „Toate călătoriile” | [x] | [09](screenshots/09-admin-toate-calatoriile.png) |
| T14 | ana | Roma → schimbă responsabilul „Vizită la Muzeele Vaticanului” în bogdan | salvat, mesaj „Activitatea a fost atribuită” | [x] | [05](screenshots/05-pagina-calatoriei-organizator.png) |
| T15 | ana | Roma → schimbă statusul unei activități | statusul nou salvat | [x] | |
| T16 | ana | Activitățile mele | activitățile atribuite ei („Rezervarea cabanei”, Bucegi) | [x] | [11](screenshots/11-activitatile-mele.png) |
| T17 | bogdan | schimbă statusul „Rezervarea cazării” | salvat, rămâne pe „Activitățile mele” | [ ] | |
| T18 | ana | Bucegi (doar participant) | status modificabil doar la „Rezervarea cabanei”, atribuită ei; la cealaltă, doar badge | [x] | [08](screenshots/08-pagina-calatoriei-participant.png) |
| T19 | ana | POST manual la `/Assignments/ChangeStatus` pe o activitate neatribuită ei, din altă călătorie | refuzat cu mesaj, statusul nu se schimbă | [x] | |
| T20 | ana | POST manual la `/Assignments/Assign` cu un user care nu e în călătorie | refuzat, „Activitatea poate fi atribuită doar cuiva din călătorie” | [x] | |

## Rareș: cerința 5

Testat pe 13.12.2026; T34 pe 16.12.2026.

| # | Cont | Pași | Rezultat așteptat | OK | Captură |
| --- | --- | --- | --- | --- | --- |
| T21 | ana | Roma → Adaugă activitate → trimite formularul gol | mesaj sub titlu, descriere și cele două date, nimic salvat | [x] | |
| T22 | ana | data de început 20.01.2027, de finalizare 10.01.2027 | „Data de finalizare trebuie să fie după data de început” (validare pe server) | [x] | |
| T23 | ana | completează corect, fără imagine și fără link video | „Adăugați o imagine sau un link video” | [x] | |
| T24 | ana | încarcă un fișier `.pdf` în loc de imagine | „Sunt permise doar imagini jpg, jpeg, png sau gif” | [x] | |
| T25 | ana | link video `https://www.google.com` | „Linkul trebuie să fie un video de pe YouTube sau Vimeo” | [x] | |
| T26 | ana | completează corect, cu o imagine `.jpg` | redirect la pagina călătoriei, mesaj „Activitatea a fost adăugată”; pe pagina activității apare imaginea | [x] | |
| T27 | ana | Editează → adaugă un link YouTube | video-ul apare pe pagina activității și pornește | [x] | |
| T28 | ana | Editează → schimbă titlul | titlul nou pe pagină, mesaj „Activitatea a fost modificată” | [x] | |
| T29 | ana | Șterge → confirmă | activitatea dispare din lista călătoriei, mesaj „Activitatea a fost ștearsă” | [x] | |
| T30 | bogdan | deschide „City break la Roma” (doar participant) | fără butonul „Adaugă activitate” | [x] | |
| T31 | bogdan | deschide o activitate din Roma | pagina activității, fără butoanele Editează și Șterge | [x] | |
| T32 | bogdan | scrie `/Activities/New?tripId=1` | redirect la listă, „Doar organizatorul poate adăuga activități” | [x] | |
| T33 | cristina | scrie `/Activities/Show/4` (activitate din Bucegi, unde nu participă) | redirect la listă, „Nu aveți acces la această activitate” | [x] | |
| T34 | ana | Roma (15.04-18.04.2027) → activitate care se termină pe 25.04.2027 | „Activitatea trebuie să se termine până la finalul călătoriei (18.04.2027)” | [ ] | |

### Partea lui Mihai, testată de Rareș

| # | Cont | Pași | Rezultat așteptat | OK | Captură |
| --- | --- | --- | --- | --- | --- |
| T35 | bogdan | Activitățile mele | apare „Rezervarea cazării” | [x] | |
| T36 | bogdan | schimbă statusul „Rezervarea cazării” | statusul nou salvat | [x] | |
| T37 | bogdan | deschide „City break la Roma” | fără butoane de editare sau ștergere a călătoriei | [x] | |

## Trello

![Board-ul la finalul Sprintului 2, partea lui Mihai](screenshots/10-trello-sprint2.png)
