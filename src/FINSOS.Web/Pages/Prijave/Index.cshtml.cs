using Microsoft.AspNetCore.Mvc.Rendering;
using FINSOS.Data;
using FINSOS.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages.Prijave;

[Authorize]
public class IndexModel(FinsosDbContext context) : PageModel
{
    public IList<Prijava> Prijave { get; set; } = new List<Prijava>();

    public SelectList KategorijeList { get; set; } = default!;
    public SelectList LokacijeList { get; set; } = default!;
    public SelectList StatusiList { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public int? KategorijaId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? LokacijaId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? StatusId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Pretraga { get; set; }

    public async Task OnGetAsync()
    {
        KategorijeList = new SelectList(await context.Kategorije.OrderBy(k => k.Naziv).ToListAsync(), "Id", "Naziv");
        LokacijeList = new SelectList(await context.Lokacije.OrderBy(l => l.Zgrada).ToListAsync(), "Id", "Naziv");
        StatusiList = new SelectList(await context.Statusi.ToListAsync(), "Id", "Naziv");

        var upit = context.Prijave
            .Include(p => p.Kategorija)
            .Include(p => p.Lokacija)
            .Include(p => p.Status)
            .Include(p => p.Korisnik)
            .AsQueryable();

        if (KategorijaId.HasValue)
        {
            upit = upit.Where(p => p.KategorijaId == KategorijaId);
        }

        if (LokacijaId.HasValue)
        {
            upit = upit.Where(p => p.LokacijaId == LokacijaId);
        }

        if (StatusId.HasValue)
        {
            upit = upit.Where(p => p.StatusId == StatusId);
        }

        if (!string.IsNullOrWhiteSpace(Pretraga))
        {
            upit = upit.Where(p => p.Naslov.Contains(Pretraga) || p.Opis.Contains(Pretraga));
        }

        Prijave = await upit.OrderByDescending(p => p.DatumPrijave).ToListAsync();
    }
}
