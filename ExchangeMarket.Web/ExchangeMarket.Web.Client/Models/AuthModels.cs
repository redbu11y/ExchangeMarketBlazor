using System.ComponentModel.DataAnnotations;

namespace ExchangeMarket.Web.Client.Models;

public record UserDto(string Id, string Email, string FullName, IList<string> Roles);

public class UpdateProfileDto
{
    [Required,MaxLength(100)]
    public string FullName  { get; set; } = string.Empty;
}