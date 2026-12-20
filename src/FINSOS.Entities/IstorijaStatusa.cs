namespace FINSOS.Entities;

public class IstorijaStatusa
{
    public int Id { get; set; }

    public int PrijavaId { get; set; }
    public Prijava? Prijava { get; set; }

    public int StatusId { get; set; }
    public StatusPrijave? Status { get; set; }

    public DateTime DatumPromene { get; set; } = DateTime.Now;

    public string? Napomena { get; set; }
}
