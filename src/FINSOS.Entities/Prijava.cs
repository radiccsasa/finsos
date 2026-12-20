using System.ComponentModel.DataAnnotations;

namespace FINSOS.Entities;

public class Prijava
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Naslov { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Opis { get; set; } = string.Empty;

    [Required]
    public DateTime DatumPrijave { get; set; } = DateTime.Now;

    public int KorisnikId { get; set; }
    public Korisnik? Korisnik { get; set; }

    public int KategorijaId { get; set; }
    public Kategorija? Kategorija { get; set; }

    public int LokacijaId { get; set; }
    public Lokacija? Lokacija { get; set; }

    public int StatusId { get; set; }
    public StatusPrijave? Status { get; set; }

    public ICollection<IstorijaStatusa> Istorija { get; set; } = new List<IstorijaStatusa>();

    public ICollection<Korisnik> Tehnicari { get; set; } = new List<Korisnik>();
}
