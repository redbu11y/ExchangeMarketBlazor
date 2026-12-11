using System.ComponentModel.DataAnnotations;

namespace ExchangeMarket.Web.Client.Models;

public record CategoryDto(int Id, string Name);
public class CategoryRequestDto
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;
}