
using System.ComponentModel.DataAnnotations;
namespace BackEnd.Models;

public class RefreshRequestDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
