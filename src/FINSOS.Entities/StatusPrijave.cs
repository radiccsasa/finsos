using System.ComponentModel.DataAnnotations;

namespace FINSOS.Entities;

public class StatusPrijave
{
    public int Id { get; set; }

    [Required, MaxLength(30)]
    public string Naziv { get; set; } = string.Empty;

    public ICollection<Prijava> Prijave { get; set; } = new List<Prijava>();

    public ICollection<IstorijaStatusa> Istorija { get; set; } = new List<IstorijaStatusa>();
}
