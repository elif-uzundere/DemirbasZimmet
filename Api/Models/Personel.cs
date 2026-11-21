namespace Api.Models;

public class Personel
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = "";
    public string? Telefon { get; set; }

    public int BirimId { get; set; }      // yabancı anahtar (FK)
    public Birim? Birim { get; set; }
}