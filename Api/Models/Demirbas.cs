namespace Api.Models;

public class Demirbas
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
    public string SeriNo { get; set; } = "";
    public string Kategori { get; set; } = "";
    public string Durum { get; set; } = "Depoda";   // Depoda / Zimmetli / Arizali

    public int BirimId { get; set; }      // yabancı anahtar (FK)
    public Birim? Birim { get; set; }
}