# FINSOS

Projekat iz predmeta **SI2** (Fakultet inženjerskih nauka).

Web aplikacija za prijavu i praćenje tehničkih problema na fakultetu (kvarovi računarske opreme, problemi sa internetom, neispravni projektori, oštećenja u učionicama i sl.).

## Funkcionalnosti

- Prijava problema (naslov, opis, kategorija, lokacija, datum prijave, status)
- Pregled, pretraga i filtriranje prijava (po kategoriji, lokaciji, statusu...)
- Izmena podataka, ažuriranje statusa i brisanje prijava
- Istorija promena statusa svake prijave (tok rešavanja problema)
- Dodela tehničara prijavama
- Statistika: broj prijava po kategorijama i statusima
- Jednostavan login (uloge: korisnik koji prijavljuje, tehničar, administrator)

## Tehnologije

- ASP.NET Core (Razor Pages)
- C#
- Entity Framework Core 10
- SQLite

## Struktura solution-a

- **FINSOS.Web** (Razor Pages) — korisnički interfejs
- **FINSOS.Entities** — modeli baze podataka (entiteti)
- **FINSOS.Data** — DbContext, konfiguracija baze i seed podaci

## Šema baze

| Tabela | Opis |
|---|---|
| Korisnici | prijavljuje problem / tehničar / administrator |
| Kategorije | Hardver, Softver, Mreža, Nameštaj, Elektrika, Ostalo |
| Lokacije | Zgrada, Sprat, Broj učionice |
| Statusi | Prijavljeno, U obradi, Rešeno, Odbijeno |
| Prijave | glavna tabela prijavljenih problema |
| IstorijaStatusa | log promena statusa svake prijave |
| PrijavaTehnicar | spojna tabela (many-to-many: prijava ↔ tehničar) |

## Pokretanje

1. Otvoriti `FINSOS.slnx` u Visual Studio 2026
2. Restore NuGet pakete
3. Pokrenuti aplikaciju (F5) — baza i test podaci se kreiraju automatski
