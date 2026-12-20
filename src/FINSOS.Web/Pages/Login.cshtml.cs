using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using FINSOS.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FINSOS.Web.Pages;

public class LoginModel(FinsosDbContext context) : PageModel
{
    [BindProperty, Required, EmailAddress, Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [BindProperty, Required, Display(Name = "Lozinka")]
    public string Lozinka { get; set; } = string.Empty;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var korisnik = await context.Korisnici.FirstOrDefaultAsync(k => k.Email == Email);

        if (korisnik is null || !LozinkaHelper.Proveri(Lozinka, korisnik.LozinkaHash))
        {
            ModelState.AddModelError(string.Empty, "Pogrešan email ili lozinka.");
            return Page();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
            new(ClaimTypes.Name, korisnik.PunoIme),
            new(ClaimTypes.Email, korisnik.Email),
            new(ClaimTypes.Role, korisnik.Uloga.ToString()),
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToPage("/Index");
    }
}
