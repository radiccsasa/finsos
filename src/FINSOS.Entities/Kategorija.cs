using System.ComponentModel.DataAnnotations;

namespace FINSOS.Entities;

public class Kategorija
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Naziv { get; set; } = string.Empty;

    public ICollection<Prijava> Prijave { get; set; } = new List<Prijava>();
}
