using FINSOS.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages;

public class IndexModel(FinsosDbContext context) : PageModel
{
    public int Ukupno { get; set; }
    public int Otvorene { get; set; }
    public int Resene { get; set; }

    public async Task OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            Ukupno = await context.Prijave.CountAsync();
            Resene = await context.Prijave.CountAsync(p => p.Status!.Naziv == "Rešeno");
            Otvorene = Ukupno - Resene - await context.Prijave.CountAsync(p => p.Status!.Naziv == "Odbijeno");
        }
    }
}
