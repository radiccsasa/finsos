using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FINSOS.Data;
using FINSOS.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages.Prijave;

[Authorize]
public class CreateModel(FinsosDbContext context) : PageModel
{
    [BindProperty, Required, MaxLength(100), Display(Name = "Naslov")]
    public string Naslov { get; set; } = string.Empty;

    [BindProperty, Required, MaxLength(1000), Display(Name = "Opis")]
    public string Opis { get; set; } = string.Empty;

    [BindProperty, Required, Display(Name = "Kategorija")]
    public int KategorijaId { get; set; }

    [BindProperty, Required, Display(Name = "Lokacija")]
    public int LokacijaId { get; set; }

    public SelectList KategorijeList { get; set; } = default!;
    public SelectList LokacijeList { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await UcitajListeAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await UcitajListeAsync();
            return Page();
        }

        var korisnikId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var prijavljenoStatus = await context.Statusi.FirstAsync(s => s.Naziv == "Prijavljeno");

        var prijava = new Prijava
        {
            Naslov = Naslov,
            Opis = Opis,
            KategorijaId = KategorijaId,
            LokacijaId = LokacijaId,
            KorisnikId = korisnikId,
            StatusId = prijavljenoStatus.Id,
            DatumPrijave = DateTime.Now,
        };
        context.Prijave.Add(prijava);
        await context.SaveChangesAsync();

        context.IstorijaStatusa.Add(new IstorijaStatusa
        {
            PrijavaId = prijava.Id,
            StatusId = prijavljenoStatus.Id,
            DatumPromene = prijava.DatumPrijave,
            Napomena = "Prijava kreirana.",
        });
        await context.SaveChangesAsync();

        return RedirectToPage("Index");
    }

    private async Task UcitajListeAsync()
    {
        KategorijeList = new SelectList(await context.Kategorije.OrderBy(k => k.Naziv).ToListAsync(), "Id", "Naziv");
        LokacijeList = new SelectList(await context.Lokacije.OrderBy(l => l.Zgrada).ToListAsync(), "Id", "Naziv");
    }
}
