namespace BellissimiVini.Models;

public sealed class Emplacement
{
    public int Id { get; set; }
    public int IdZone { get; set; }
    public int Range { get; set; }
    public int Colonne { get; set; }
    public int CapaciteMax { get; set; }
}
