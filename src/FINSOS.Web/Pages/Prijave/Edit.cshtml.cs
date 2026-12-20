using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using FINSOS.Data;
using FINSOS.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages.Prijave;

[Authorize]
public class EditModel(FinsosDbContext context) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    [BindProperty, Required, MaxLength(100), Display(Name = "Naslov")]
    public string Naslov { get; set; } = string.Empty;

    [BindProperty, Required, MaxLength(1000), Display(Name = "Opis")]
    public string Opis { get; set; } = string.Empty;

    [BindProperty, Required, Display(Name = "Kategorija")]
    public int KategorijaId { get; set; }

    [BindProperty, Required, Display(Name = "Lokacija")]
    public int LokacijaId { get; set; }

    [BindProperty, Required, Display(Name = "Status")]
    public int StatusId { get; set; }

    [BindProperty, Display(Name = "Napomena uz promenu statusa")]
    public string? Napomena { get; set; }

    [BindProperty, Display(Name = "Dodeljeni tehničari")]
    public List<int> OdabraniTehnicariId { get; set; } = new();

    public SelectList KategorijeList { get; set; } = default!;
    public SelectList LokacijeList { get; set; } = default!;
    public SelectList StatusiList { get; set; } = default!;
    public List<Korisnik> SviTehnicari { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var prijava = await context.Prijave
            .Include(p => p.Tehnicari)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prijava is null)
        {
            return NotFound();
        }

        Id = prijava.Id;
        Naslov = prijava.Naslov;
        Opis = prijava.Opis;
        KategorijaId = prijava.KategorijaId;
        LokacijaId = prijava.LokacijaId;
        StatusId = prijava.StatusId;
        OdabraniTehnicariId = prijava.Tehnicari.Select(t => t.Id).ToList();

        await UcitajListeAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await UcitajListeAsync();
            return Page();
        }

        var prijava = await context.Prijave
            .Include(p => p.Tehnicari)
            .FirstOrDefaultAsync(p => p.Id == Id);

        if (prijava is null)
        {
            return NotFound();
        }

        var statusPromenjen = prijava.StatusId != StatusId;

        prijava.Naslov = Naslov;
        prijava.Opis = Opis;
        prijava.KategorijaId = KategorijaId;
        prijava.LokacijaId = LokacijaId;
        prijava.StatusId = StatusId;

        prijava.Tehnicari.Clear();
        if (OdabraniTehnicariId.Any())
        {
            var tehnicari = await context.Korisnici
                .Where(k => OdabraniTehnicariId.Contains(k.Id) && k.Uloga == UlogaKorisnika.Tehnicar)
                .ToListAsync();
            foreach (var tehnicar in tehnicari)
            {
                prijava.Tehnicari.Add(tehnicar);
            }
        }

        if (statusPromenjen)
        {
            context.IstorijaStatusa.Add(new IstorijaStatusa
            {
                PrijavaId = prijava.Id,
                StatusId = StatusId,
                DatumPromene = DateTime.Now,
                Napomena = string.IsNullOrWhiteSpace(Napomena) ? null : Napomena,
            });
        }

        await context.SaveChangesAsync();
        return RedirectToPage("Details", new { id = prijava.Id });
    }

    private async Task UcitajListeAsync()
    {
        KategorijeList = new SelectList(await context.Kategorije.OrderBy(k => k.Naziv).ToListAsync(), "Id", "Naziv");
        LokacijeList = new SelectList(await context.Lokacije.OrderBy(l => l.Zgrada).ToListAsync(), "Id", "Naziv");
        StatusiList = new SelectList(await context.Statusi.ToListAsync(), "Id", "Naziv");
        SviTehnicari = await context.Korisnici.Where(k => k.Uloga == UlogaKorisnika.Tehnicar).ToListAsync();
    }
}
