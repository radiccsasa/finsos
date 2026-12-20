# FINFix

Projekat iz predmeta **SI2** (Fakultet inženjerskih nauka).

Web aplikacija za prijavu i praćenje tehničkih problema na fakultetu (kvarovi računarske opreme, problemi sa internetom, neispravni projektori, oštećenja u učionicama i sl.).

## Funkcionalnosti

- Prijava problema (naslov, opis, kategorija, lokacija, datum prijave, status)
- Pregled, pretraga i filtriranje prijava (po kategoriji, lokaciji, statusu...)
- Izmena podataka, ažuriranje statusa i brisanje prijava
- Statistika: broj prijava po kategorijama i statusima

## Tehnologije

- ASP.NET Core (Razor Pages)
- C#
- Entity Framework Core
- SQLite

## Struktura solution-a

- **Web app** (Razor Pages) — korisnički interfejs
- **Biblioteka za entitete** — modeli baze podataka
- **Biblioteka za bazu** — DbContext i konfiguracija baze

## Pokretanje

1. Otvoriti `.sln` fajl u Visual Studio 2026
2. Restore NuGet pakete
3. Pokrenuti aplikaciju (F5)
