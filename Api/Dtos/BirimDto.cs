using System.ComponentModel.DataAnnotations;

namespace Api.Dtos;

public class BirimDto
{
    [Required, StringLength(100)]
    public string Ad { get; set; } = "";
}