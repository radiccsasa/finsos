namespace FINSOS.Web.Helpers;

public static class StatusBadge
{
    public static string CssKlasa(string? nazivStatusa) => nazivStatusa switch
    {
        "Prijavljeno" => "bg-primary",
        "U obradi" => "bg-warning text-dark",
        "Rešeno" => "bg-success",
        "Odbijeno" => "bg-danger",
        _ => "bg-secondary"
    };

    public static string Ikonica(string? nazivStatusa) => nazivStatusa switch
    {
        "Prijavljeno" => "bi-flag",
        "U obradi" => "bi-gear",
        "Rešeno" => "bi-check-circle",
        "Odbijeno" => "bi-x-circle",
        _ => "bi-question-circle"
    };
}
