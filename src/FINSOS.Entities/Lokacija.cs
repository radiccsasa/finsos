using System.ComponentModel.DataAnnotations;

namespace FINSOS.Entities;

public class Lokacija
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Zgrada { get; set; } = string.Empty;

    [Required]
    public int Sprat { get; set; }

    [Required, MaxLength(20)]
    public string BrojUcionice { get; set; } = string.Empty;

    public ICollection<Prijava> Prijave { get; set; } = new List<Prijava>();

    public string Naziv => $"{Zgrada}, sprat {Sprat}, učionica {BrojUcionice}";
}
