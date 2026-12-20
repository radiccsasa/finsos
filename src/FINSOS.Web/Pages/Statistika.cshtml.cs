using FINSOS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages;

[Authorize]
public class StatistikaModel(FinsosDbContext context) : PageModel
{
    public int UkupnoPrijava { get; set; }
    public List<(string Naziv, int Broj)> PoKategoriji { get; set; } = new();
    public List<(string Naziv, int Broj)> PoStatusu { get; set; } = new();
    public List<(string Naziv, int Broj)> PoLokaciji { get; set; } = new();

    public async Task OnGetAsync()
    {
        UkupnoPrijava = await context.Prijave.CountAsync();

        PoKategoriji = await context.Kategorije
            .Select(k => new { k.Naziv, Broj = k.Prijave.Count })
            .OrderByDescending(x => x.Broj)
            .Select(x => ValueTuple.Create(x.Naziv, x.Broj))
            .ToListAsync();

        PoStatusu = await context.Statusi
            .Select(s => new { s.Naziv, Broj = s.Prijave.Count })
            .OrderByDescending(x => x.Broj)
            .Select(x => ValueTuple.Create(x.Naziv, x.Broj))
            .ToListAsync();

        PoLokaciji = await context.Lokacije
            .Select(l => new { l.Naziv, Broj = l.Prijave.Count })
            .OrderByDescending(x => x.Broj)
            .Select(x => ValueTuple.Create(x.Naziv, x.Broj))
            .ToListAsync();
    }
}
