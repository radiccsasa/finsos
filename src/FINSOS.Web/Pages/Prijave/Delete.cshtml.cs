using FINSOS.Data;
using FINSOS.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages.Prijave;

[Authorize(Roles = "Administrator")]
public class DeleteModel(FinsosDbContext context) : PageModel
{
    [BindProperty]
    public Prijava Prijava { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var prijava = await context.Prijave
            .Include(p => p.Kategorija)
            .Include(p => p.Lokacija)
            .Include(p => p.Status)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (prijava is null)
        {
            return NotFound();
        }

        Prijava = prijava;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var prijava = await context.Prijave.FindAsync(id);
        if (prijava is not null)
        {
            context.Prijave.Remove(prijava);
            await context.SaveChangesAsync();
        }

        return RedirectToPage("Index");
    }
}
