using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public class ZimmetDto
{
    [Range(1, int.MaxValue)]
    public int DemirbasId { get; set; }

    [Range(1, int.MaxValue)]
    public int PersonelId { get; set; }

    [StringLength(250)]
    public string? Aciklama { get; set; }
}