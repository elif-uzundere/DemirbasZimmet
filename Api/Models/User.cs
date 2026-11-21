namespace Api.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";   // Admin / User

    public int? PersonelId { get; set; }          // opsiyonel FK
    public Personel? Personel { get; set; }
}