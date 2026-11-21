namespace Api.Models;

public class Birim
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";

    public List<Personel> Personeller { get; set; } = new();
    public List<Demirbas> Demirbaslar { get; set; } = new();
}