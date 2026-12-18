using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public class PersonelDto
{
    [Required, StringLength(100)]
    public string AdSoyad { get; set; } = "";

    [StringLength(20)]
    public string? Telefon { get; set; }

    [Range(1, int.MaxValue)]
    public int BirimId { get; set; }
}