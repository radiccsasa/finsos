using FINSOS.Entities;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Data;

public static class DbSeeder
{
    public static void Seed(FinsosDbContext context)
    {
        context.Database.Migrate();

        if (context.Korisnici.Any())
        {
            return; // baza je vec popunjena
        }

        var kategorije = new[]
        {
            new Kategorija { Naziv = "Hardver" },
            new Kategorija { Naziv = "Softver" },
            new Kategorija { Naziv = "Mreža" },
            new Kategorija { Naziv = "Nameštaj" },
            new Kategorija { Naziv = "Električne instalacije" },
            new Kategorija { Naziv = "Ostalo" },
        };
        context.Kategorije.AddRange(kategorije);

        var lokacije = new[]
        {
            new Lokacija { Zgrada = "Zgrada A", Sprat = 1, BrojUcionice = "105" },
            new Lokacija { Zgrada = "Zgrada A", Sprat = 2, BrojUcionice = "210" },
            new Lokacija { Zgrada = "Zgrada B", Sprat = 0, BrojUcionice = "Amfiteatar 1" },
            new Lokacija { Zgrada = "Zgrada B", Sprat = 3, BrojUcionice = "301" },
            new Lokacija { Zgrada = "Zgrada D", Sprat = 0, BrojUcionice = "D-66" },
            new Lokacija { Zgrada = "Zgrada D", Sprat = 0, BrojUcionice = "D-62" },
        };
        context.Lokacije.AddRange(lokacije);

        var statusi = new[]
        {
            new StatusPrijave { Naziv = "Prijavljeno" },
            new StatusPrijave { Naziv = "U obradi" },
            new StatusPrijave { Naziv = "Rešeno" },
            new StatusPrijave { Naziv = "Odbijeno" },
        };
        context.Statusi.AddRange(statusi);

        var korisnici = new[]
        {
            new Korisnik { Ime = "Ana", Prezime = "Administratorka", Email = "admin@fin.kg.ac.rs", Uloga = UlogaKorisnika.Administrator, LozinkaHash = LozinkaHelper.Hesiraj("admin123") },
            new Korisnik { Ime = "Marko", Prezime = "Tehničarević", Email = "marko.tehnicar@fin.kg.ac.rs", Uloga = UlogaKorisnika.Tehnicar, LozinkaHash = LozinkaHelper.Hesiraj("tehnicar123") },
            new Korisnik { Ime = "Jovana", Prezime = "Popravkić", Email = "jovana.tehnicar@fin.kg.ac.rs", Uloga = UlogaKorisnika.Tehnicar, LozinkaHash = LozinkaHelper.Hesiraj("tehnicar123") },
            new Korisnik { Ime = "Petar", Prezime = "Petrović", Email = "petar@student.fin.kg.ac.rs", Uloga = UlogaKorisnika.Prijavilac, LozinkaHash = LozinkaHelper.Hesiraj("student123") },
            new Korisnik { Ime = "Milica", Prezime = "Milić", Email = "milica@student.fin.kg.ac.rs", Uloga = UlogaKorisnika.Prijavilac, LozinkaHash = LozinkaHelper.Hesiraj("student123") },
        };
        context.Korisnici.AddRange(korisnici);

        context.SaveChanges();

        var prijavljeno = statusi[0];
        var uObradi = statusi[1];
        var reseno = statusi[2];

        var prijave = new[]
        {
            new Prijava
            {
                Naslov = "Projektor ne radi",
                Opis = "Projektor u učionici se ne pali, verovatno je pregorela lampa.",
                DatumPrijave = DateTime.Now.AddDays(-5),
                Korisnik = korisnici[3],
                Kategorija = kategorije[0],
                Lokacija = lokacije[0],
                Status = reseno,
            },
            new Prijava
            {
                Naslov = "Nema interneta",
                Opis = "WiFi signal je slab ili ga uopšte nema u amfiteatru.",
                DatumPrijave = DateTime.Now.AddDays(-2),
                Korisnik = korisnici[4],
                Kategorija = kategorije[2],
                Lokacija = lokacije[2],
                Status = uObradi,
                Tehnicari = new List<Korisnik> { korisnici[1] },
            },
            new Prijava
            {
                Naslov = "Polomljena stolica",
                Opis = "Jedna od stolica u učionici je polomljena i nije bezbedna za sedenje.",
                DatumPrijave = DateTime.Now.AddDays(-1),
                Korisnik = korisnici[3],
                Kategorija = kategorije[3],
                Lokacija = lokacije[1],
                Status = prijavljeno,
            },
        };
        context.Prijave.AddRange(prijave);
        context.SaveChanges();

        foreach (var prijava in prijave)
        {
            context.IstorijaStatusa.Add(new IstorijaStatusa
            {
                PrijavaId = prijava.Id,
                StatusId = prijavljeno.Id,
                DatumPromene = prijava.DatumPrijave,
                Napomena = "Prijava kreirana.",
            });
        }

        context.IstorijaStatusa.Add(new IstorijaStatusa
        {
            PrijavaId = prijave[0].Id,
            StatusId = reseno.Id,
            DatumPromene = prijave[0].DatumPrijave.AddDays(2),
            Napomena = "Zamenjena lampa, projektor radi.",
        });

        context.IstorijaStatusa.Add(new IstorijaStatusa
        {
            PrijavaId = prijave[1].Id,
            StatusId = uObradi.Id,
            DatumPromene = prijave[1].DatumPrijave.AddDays(1),
            Napomena = "Tehničar dodeljen, u toku provera opreme.",
        });

        context.SaveChanges();
    }
}
