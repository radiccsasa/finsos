using System.ComponentModel.DataAnnotations;

namespace FINSOS.Entities;

public class Korisnik
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Ime { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Prezime { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string LozinkaHash { get; set; } = string.Empty;

    [Required]
    public UlogaKorisnika Uloga { get; set; }

    public ICollection<Prijava> PrijavljenePrijave { get; set; } = new List<Prijava>();

    public ICollection<Prijava> DodeljenePrijave { get; set; } = new List<Prijava>();

    public string PunoIme => $"{Ime} {Prezime}";
}
