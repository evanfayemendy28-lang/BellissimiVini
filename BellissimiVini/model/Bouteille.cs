namespace BellissimiVini.Models;

public sealed class Bouteille
{
    public int Id_Bouteille { get; set; }
    public string CodeBarre { get; set; } = string.Empty;
    public DateTime? DateEntree { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Prix { get; set; }
    public string Region { get; set; } = string.Empty;
    public string Types { get; set; } = string.Empty;
}
