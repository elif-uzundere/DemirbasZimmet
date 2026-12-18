using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public class DemirbasDto
{
    [Required, StringLength(100)]
    public string Ad { get; set; } = "";

    [Required, StringLength(50)]
    public string SeriNo { get; set; } = "";

    [Required, StringLength(50)]
    public string Kategori { get; set; } = "";

    [RegularExpression("^(Depoda|Arizali)$", ErrorMessage = "Durum Depoda veya Arizali olmalı.")]
    public string Durum { get; set; } = "Depoda";

    [Range(1, int.MaxValue)]
    public int BirimId { get; set; }
}