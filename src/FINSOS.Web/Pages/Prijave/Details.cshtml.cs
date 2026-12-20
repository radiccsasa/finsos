using FINSOS.Data;
using FINSOS.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages.Prijave;

[Authorize]
public class DetailsModel(FinsosDbContext context) : PageModel
{
    public Prijava Prijava { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var prijava = await context.Prijave
            .Include(p => p.Kategorija)
            .Include(p => p.Lokacija)
            .Include(p => p.Status)
            .Include(p => p.Korisnik)
            .Include(p => p.Tehnicari)
            .Include(p => p.Istorija).ThenInclude(i => i.Status)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prijava is null)
        {
            return NotFound();
        }

        Prijava = prijava;
        return Page();
    }
}
