namespace Api.Models;

public class ZimmetKaydi
{
    public int Id { get; set; }

    public int DemirbasId { get; set; }   // FK
    public Demirbas? Demirbas { get; set; }

    public int PersonelId { get; set; }   // FK
    public Personel? Personel { get; set; }

    public DateTime VerilisTarihi { get; set; } = DateTime.UtcNow;
    public DateTime? IadeTarihi { get; set; }   // null = hâlâ zimmetli
    public string? Aciklama { get; set; }
}